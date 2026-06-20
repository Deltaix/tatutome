# Release Process

## Step 1

- Build the game without errors in Unity.
- Update `CHANGELOG.md` and `README.md`.
- Commit changes in `develop`

## Step 2

- Open a Pull Request against main, you can paste the new changelog into the description.

## Step 3

- Merge the PR

## Step 4

- Click on releases inside GitHub.
- Click **Draft a new release**.
- Choose a tag version (`v0.3.0`, `v1.0.0-demo`...)
- Title the release, paste the changelog into the description, and upload the built game.
- Click **publish release**.

## Step 5

- `develop` is now behind `main`, so you should update the branch.
