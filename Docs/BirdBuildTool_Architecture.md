# BirdBuildTool Architecture

## Vision

BirdBuildTool is **not** a CMake wrapper. It is a backend-independent
build platform.

                    Bird Project
                         │
                 Bird Frontend
                         │
                 Semantic Analysis
                         │
                  Build Graph (IR)
                         │
          ┌──────────────┼──────────────┐
          ▼              ▼              ▼
     CMake Backend  Native Backend  Meson Backend

The Build Graph is the single source of truth. CMake is only one backend
implementation.

------------------------------------------------------------------------

## Design Goals

-   Backend independent
-   Modular architecture
-   Graph-based build model
-   Incremental compilation
-   Patch builds for Live Coding
-   Multiple backend support
-   Cross-platform
-   IDE independent
-   Engine independent
-   Toolchain independent

------------------------------------------------------------------------

# Repository Layout

``` text
BirdBuildTool/

├── Source/
│   ├── Core/
│   │   ├── Common/
│   │   ├── Model/
│   │   ├── Graph/
│   │   ├── Algorithms/
│   │   ├── Validation/
│   │   └── Scheduling/
│   │
│   ├── Frontends/
│   │   └── Bird/
│   │
│   ├── Backends/
│   │   ├── CMake/
│   │   ├── Native/
│   │   ├── Meson/
│   │   └── Premake/
│   │
│   ├── CLI/
│   ├── Generator/
│   └── Templates/
│
├── Tests/
├── Docs/
└── ThirdParty/
```

------------------------------------------------------------------------

# Responsibilities

## Core

Contains backend-independent logic only.

### Common

-   UUID
-   Version
-   Path
-   Hash
-   Result
-   Diagnostics
-   Logger

### Model

Defines the Intermediate Representation (IR).

-   Workspace
-   Project
-   Target
-   Dependency
-   Toolchain
-   Platform
-   Configuration
-   SourceFile
-   Package

### Graph

Contains the Build Graph.

Responsible for:

-   dependency graph
-   node management
-   edge management

### Algorithms

Implements:

-   topological sort
-   cycle detection
-   dependency traversal
-   incremental rebuild analysis
-   parallel scheduling

### Validation

Responsible for:

-   duplicate targets
-   invalid dependencies
-   missing files
-   cyclic dependencies
-   configuration validation

### Scheduling

Responsible for build execution planning.

-   full build
-   incremental build
-   patch build
-   parallel build

------------------------------------------------------------------------

# Frontends

Frontends convert project descriptions into the Build Graph.

Future frontends:

-   Bird language
-   JSON
-   TOML
-   GUI editor

------------------------------------------------------------------------

# Backends

Backends consume the Build Graph.

Initial backend:

-   CMake

Future:

-   Native Bird backend
-   Meson
-   Premake

Backends never modify the graph.

------------------------------------------------------------------------

# CLI

Commands

    bird new
    bird configure
    bird build
    bird clean
    bird install
    bird package
    bird rebuild
    bird doctor

CLI contains no business logic.

------------------------------------------------------------------------

# Generator

Responsible for creating projects and code.

Examples

    bird new engine
    bird new project
    bird new module
    bird new plugin
    bird new class
    bird new component
    bird new system

Uses templates only.

------------------------------------------------------------------------

# Build Pipeline

    Bird Project
          │
    Frontend
          │
    Semantic Analysis
          │
    Build Graph
          │
    Validation
          │
    Scheduling
          │
    Backend
          │
    Compiler

------------------------------------------------------------------------

# Build Modes

-   Configure
-   Full
-   Incremental
-   Patch (Live Coding)
-   Install
-   Package

------------------------------------------------------------------------

# Packaging Philosophy

BirdBuildTool only builds binaries.

Separate tools:

-   BirdHeaderTool
-   BirdCooker
-   BirdPackager
-   BirdAutomation
-   BirdLiveTool

------------------------------------------------------------------------

# Dependency Categories

1.  Internal Library
2.  External Runtime
3.  SDK Dependency
4.  Tool Dependency
5.  System Runtime

Packaging decisions are based on dependency category rather than DLL vs
EXE.

------------------------------------------------------------------------

# Workspace Model

    Workspace
    │
    ├── Engine
    ├── Editor
    ├── Sandbox
    └── Plugins

Projects contain targets.

Targets form a dependency graph.

------------------------------------------------------------------------

# Development Roadmap

## Milestone 1

-   Core model
-   Build Graph
-   Validation

## Milestone 2

-   Scheduling
-   Algorithms
-   Incremental analysis

## Milestone 3

-   Backend interface
-   CMake backend

## Milestone 4

-   CLI

## Milestone 5

-   Project & code generators

## Milestone 6

-   Native backend

------------------------------------------------------------------------

# Guiding Principles

-   Build Graph is the source of truth.
-   Frontends create the graph.
-   Backends consume the graph.
-   CMake is only a backend.
-   Every subsystem has one responsibility.
-   Favor composition over inheritance.
-   Keep engine projects independent of any specific build backend.
