# Security policy

## API credentials

This repository must not contain API keys, access tokens, passwords, signing keys or other credentials.

The Android client cannot securely protect a long-lived API key because values included in the Unity project or compiled application may be extracted. AI requests intended for a public or production build should therefore be routed through a secured backend that stores credentials server-side.

## Local development

- Do not place credentials in Unity scenes, prefabs or ScriptableObjects tracked by Git.
- Do not commit `.env` files, Android keystores or local secret configuration assets.
- Review staged changes before every commit.
- Revoke and replace any credential that is accidentally shared or committed.

## Reporting a problem

For security-related issues, contact the repository owner privately instead of opening a public issue containing sensitive information.
