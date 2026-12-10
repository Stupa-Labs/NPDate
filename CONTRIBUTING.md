# Contributing to NPDate

## Branches

- `dev` is the active development branch. Feature and fix work should be reviewed and merged here.
- `main` is the stable branch. Promote reviewed, green changes from `dev` after the project’s stability period.
- `release` is the release branch. A version tag created from this branch is intended to trigger the release workflow.

## Workflow

1. Create a short-lived branch from `dev`, for example `git switch -c feature/example dev`.
2. Use Conventional Commit messages.
3. Open a pull request to `dev` and wait for CI.
4. Promote reviewed changes from `dev` to `main` after CI succeeds.
5. For a release, update the project version, merge the approved `main` state into `release`, create a matching `v<version>` tag, and push the branch and tag after checking the release configuration and NuGet secret.

## Versioning

- `0.x.y-alpha.z` is for alpha releases.
- `0.x.y-beta.z` is for beta releases.
- `0.x.y` is for a stable release after the calendar accuracy gate is closed.

Branch creation on a local checkout does not publish or push anything. Configure remote tracking when the maintainer chooses to publish the branches.
