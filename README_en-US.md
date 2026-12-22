[日本語](./README.md) | [English](./README_en-US.md)

# SansaWorkSpace

**Turn virtual spaces into workspaces for individual and collaborative work.**

SansaWorkSpace is a [Project Sansa](https://github.com/mayusaki3/ProjectSansa) project that aims to bring PC-based work into XR environments and enable people to communicate and collaborate naturally.

In virtual coworking sessions, it can be difficult to see what others are working on, even when sharing the same space. We envision a workspace where PC windows become virtual tablets that users can freely position, pick up, operate, and share when needed.

## Goals

The following are development goals, not implemented features.

- **Virtual tablets:** Assign individual PC windows to multiple tablets, then position, move, resize, and operate them in virtual space.
- **Work sharing:** Share tablet screens and interactions for collaboration and demonstrations.
- **Copy and paste:** Exchange data between tablets on the same PC, and aim to support transfers between different PCs with explicit user permission.
- **Projectors:** Direct a tablet's display to a shared projection screen.
- **Virtual input devices:** Use independent devices such as pens and 3D mice according to the task.
- **Privacy and permissions:** Manage tablet sharing, window content visibility, audiences, and operation permissions separately. Also consider visibility controls for related windows such as image selection dialogs.
- **Event operations:** Combine tablet functions for different purposes, including equipment controls, megaphones, and two-way radios.

## Use cases

- Virtual coworking sessions, software development, illustration, and CG production
- Screen-based reviews, discussions, and collaborative work
- Workshops, presentations, and VR event operations

## Development approach

The initial target environment is **Windows / VRChat / SteamVR**.

The PC integration system (PC Bridge) is intended to remain independent of the XR platform, with window capture and input handling performed on the PC. Input interpretation is generally delegated to Windows and its relevant drivers.

For VRChat, the goal is to provide both world-based and avatar-based gimmicks that can be used independently and cooperate in compatible worlds. Feature parity between the two is not assumed. Future integration with platforms such as [SansaXR](https://github.com/mayusaki3/SansaXR) is also envisioned.

The project aims to operate within VRChat's SDK and terms of service. The specific methods and technical feasibility of video streaming, input delivery, voice controls, and cooperation between gimmicks remain to be validated.

## Current status

**Requirements definition (pre-implementation)** — 2026-12-22

The project is currently defining its scope, sharing model, and input approach. Formal requirements, design and test specifications, and software have not yet been created. Technical validation has not yet been performed, and no usable software release is available.

- `main`: Public project information
- `develop`: Development work
- [Development worklog](https://github.com/mayusaki3/SansaWorkSpace/blob/develop/LLM_Workspace/Worklog/sansa-workspace.md) (Japanese): Confirmed decisions and pending investigations, not a formal specification

The project refers to [HLDocS](https://github.com/mayusaki3/HLDocS) for documentation.

## License

[MIT License](./LICENSE)
