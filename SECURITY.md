# Security Policy

## Supported versions

Security fixes are released for the latest published version of the Watchlog .NET SDK.

## Reporting a vulnerability

Please do not report security vulnerabilities through public GitHub issues.

Email **contact@watchlog.dev** with a description of the issue, the affected version, and steps to reproduce. We acknowledge reports within three business days and keep you informed until the issue is resolved.

## Handling API keys

- Keep your Watchlog API key out of source control. Load it from the `WATCHLOG_API_KEY` environment variable or a secret manager.
- Rotate the key from the [Watchlog dashboard](https://www.watchlog.dev/app) if you believe it was exposed.
