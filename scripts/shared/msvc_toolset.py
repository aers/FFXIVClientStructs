from pathlib import Path
import os
import subprocess

# the STL of each toolset needs a minimum clang version, and every system must parse the same headers to get the same layouts
MSVC_TOOLSET_VERSION = "14.50"
MSVC_TOOLSET_COMPONENT = "Microsoft.VisualStudio.Component.VC.14.50.18.0.x86.x64"


def find_msvc_toolset(tools_dir: Path) -> Path:
    """The newest MSVC_TOOLSET_VERSION build in tools_dir, the folder with one folder per toolset."""
    toolsets = []
    if tools_dir.is_dir():
        toolsets = [p for p in tools_dir.iterdir() if p.is_dir() and p.name.startswith(f"{MSVC_TOOLSET_VERSION}.")]
    if not toolsets:
        raise RuntimeError(f"No MSVC {MSVC_TOOLSET_VERSION} toolset in {tools_dir}")
    return max(toolsets, key=lambda p: tuple(int(part) for part in p.name.split(".") if part.isdigit()))


def get_msvc_wine_includes(msvc_wine: Path) -> tuple[Path, Path]:
    """The MSVC include folder and the Windows SDK include folder that msvc-wine's install.sh prepared in msvc_wine."""
    # install.sh makes only the versions in msvcenv.sh usable on a case sensitive file system, and it takes the highest version in the folder
    envs = sorted(msvc_wine.glob("bin/*/msvcenv.sh"))
    if not envs:
        raise RuntimeError(f"No bin/<arch>/msvcenv.sh in {msvc_wine}, select the folder msvc-wine's install.sh was run on")
    versions: dict[str, str] = {}
    with open(envs[0]) as f:
        for line in f:
            name, separator, value = line.partition("=")
            if separator and name.strip() in ("MSVCVER", "SDKVER"):
                versions[name.strip()] = value.strip()
    msvc_version = versions.get("MSVCVER", "")
    if not msvc_version.startswith(f"{MSVC_TOOLSET_VERSION}."):
        raise RuntimeError(
            f"msvc-wine in {msvc_wine} uses MSVC {msvc_version or 'unknown'} instead of {MSVC_TOOLSET_VERSION}, "
            f"run vsdownload.py --msvc-version {MSVC_TOOLSET_VERSION} into an empty folder and install.sh on that folder"
        )
    if "SDKVER" not in versions:
        raise RuntimeError(f"No SDKVER in {envs[0]}, run msvc-wine's install.sh on {msvc_wine} again")
    return (
        msvc_wine / "vc" / "tools" / "msvc" / msvc_version / "include",
        msvc_wine / "kits" / "10" / "include" / versions["SDKVER"],
    )


class MsvcToolsetMissingError(RuntimeError):
    """install_path is the Visual Studio install to add the toolset to, None when there is no install."""

    def __init__(self, message: str, install_path: Path | None):
        super().__init__(message)
        self.install_path = install_path


def get_visual_studio_installer() -> Path:
    return Path(os.environ.get("ProgramFiles(x86)", r"C:\Program Files (x86)")) / "Microsoft Visual Studio" / "Installer"


def find_windows_msvc_toolset() -> Path:
    """The MSVC_TOOLSET_VERSION toolset of the first Visual Studio install that has it."""
    vswhere = get_visual_studio_installer() / "vswhere.exe"
    installs: list[Path] = []
    if vswhere.is_file():
        installs = [
            Path(line.strip())
            for line in subprocess.run(
                [str(vswhere), "-all", "-prerelease", "-products", "*", "-property", "installationPath"],
                capture_output=True, text=True, check=True,
            ).stdout.splitlines()
            if line.strip()
        ]
    for install in installs:
        try:
            return find_msvc_toolset(install / "VC" / "Tools" / "MSVC")
        except RuntimeError:
            continue
    if not installs:
        raise MsvcToolsetMissingError(
            f"No Visual Studio install, install Visual Studio or the Build Tools with {MSVC_TOOLSET_COMPONENT}", None
        )
    raise MsvcToolsetMissingError(
        f"No Visual Studio install has MSVC {MSVC_TOOLSET_VERSION}, add {MSVC_TOOLSET_COMPONENT} with the Visual Studio Installer",
        next((install for install in installs if (install / "VC" / "Tools" / "MSVC").is_dir()), installs[0]),
    )


def install_windows_msvc_toolset(install_path: Path):
    """Opens the Visual Studio Installer with the toolset selected, the user starts the change there."""
    # ShellExecute can show the administrator prompt of the installer, CreateProcess fails when the program needs administrator rights
    os.startfile(
        get_visual_studio_installer() / "setup.exe",
        arguments=f'modify --installPath "{install_path}" --add {MSVC_TOOLSET_COMPONENT}',
    )


def use_windows_msvc_toolset():
    """Makes a clang in this process use the MSVC_TOOLSET_VERSION toolset instead of the newest one."""
    # clang reads VCToolsInstallDir before it looks for installs, and IDA does not give clang an option value as a separate argument
    os.environ["VCToolsInstallDir"] = str(find_windows_msvc_toolset()) + os.sep
