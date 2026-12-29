# Contributing to This Project

Thank you for considering contributing to this project! We welcome issues, feature requests, and pull requests to improve the project and make it more useful to everyone. This document outlines the contribution process to help you get started.

---

## How You Can Contribute

### 1. Reporting Issues
If you find a bug or have a suggestion, please open an issue.

- **Search Existing Issues:** Before creating a new issue, search the [Issues](../../issues) to see if it already exists.  
- **Provide Details:** Clearly describe the problem or suggestion, including steps to reproduce the issue (if applicable). Include information about your environment (e.g., .NET version, operating system) if it's a bug report.

### 2. Suggesting Features
We’re always open to ideas that can make the project better.

- **Describe the Feature:** Explain the purpose of the feature and how it will benefit users.  
- **Include Mockups or Examples:** If applicable, share code snippets or sketches to clarify your idea.

### 3. Submitting Code via Pull Requests (PRs)
We welcome code contributions! To ensure smooth collaboration, please follow these guidelines:

1. **Fork the Repository:**  
   Create your fork of the repository and clone it locally.

2. **Create a New Branch:**  
   Name your branch descriptively, such as `feature/add-auth-support` or `bugfix/fix-null-pointer`.

3. **Write Clear and Documented Code:**  
   - Follow the project's coding conventions.
   - Add concise XML `<summary>` documentation to every new or changed C# method and property. Focus on usage and behavior rather than repeating signatures; follow the repository's [C# API documentation skill](.github/skills/csharp-api-documentation/SKILL.md).
   - Ensure your code is fully tested.

4. **Document Changes in Docusaurus:**  
   - All changes must be documented in the [Docusaurus documentation](./docs/README.md).
   - Update or create relevant documentation files explaining the feature or fix.

5. **Test Your Changes:**  
   - Write unit tests and ensure existing tests pass.
   - Use the latest supported versions of .NET and related dependencies.

6. **Open a Pull Request:**  
   - Provide a clear and concise description of the changes in the PR.
   - Reference related issues by including `Closes #issue-number` in the description.
   - Include instructions for testing the changes (if needed).

---

## Coding Standards

- **Code Style:** Adhere to the coding conventions of the .NET ecosystem (e.g., [Microsoft's C# Coding Conventions](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)).  
- **Commit Messages:** Use clear and descriptive commit messages.
