---
name: webgl-build-empties-last-output
description: Building a second WebGL variant (Web, Site, Meta) deletes the Build folder of the one built just before it, even though the output folders differ; copy the first away before building the second.
type: project
---

Seen 30 Dec 2026 (Phase 1 run): building `Builds/Site` emptied `Builds/Web/Build`, and building Web again emptied `Builds/Site/Build`.

- Copy a finished build out of `Builds/` before starting the next variant, then copy it back and compare hashes.
- After any build session, check that both `Builds/Web/Build` and `Builds/Site/Build` hold four files.
