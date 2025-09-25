# Project Launcher 
---
### Project description:
Project Launcher is going to be a console application aiding in indexing and 
launching projects. The core idea stems from the annoyance of having to 
navigate through the filesystem and running the application.
Project Launcher will handle this for you by keeping track of certain folders, 
letting you navigate through and launch for you.

### Tech
The language Projet Launcher will be written in is c#.
The reason for this choice is the speed of creating.
Performance is not essential is this project so other languages like c++ and Rust have 
been sorted out due to longer and more complex creation project.

### Techincal
- Functions
  - OsDetector();
    - The Operating System detector function handles the crossplatform functionality
      It does this by simpling detecting your operating system before anything
      Making sure setup of directories for the program will be created and will be created
      In the correct locations. Along with the other correct functions being used for
      Os specific tasks. The functions returns either W, L, M for Windows, Linux or Mac 
  - SetupCheck();
    - The setup check function handles checking/creating the needed directory for project indexing
   