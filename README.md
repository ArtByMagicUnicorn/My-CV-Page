# Martina CV & Portfolio

A bilingual CV and portfolio website built with Blazor WebAssembly and deployed to Azure Static Web Apps.

The site presents my professional background, education, technical skills, projects and experience, alongside a more personal section about who I am beyond work.

Live site: www.martinahalldin.se

## Features

- Responsive CV and portfolio
- English and Swedish language support
- Professional profile and education
- Technical skills grouped by area
- Selected development and cloud projects
- Expandable work experience
- Personal "Beyond the Clouds" section
- Responsive navigation for desktop and mobile
- Static CV data loaded from JSON
- Automated deployment with GitHub Actions
- Custom domain hosted through Azure Static Web Apps

## Tech Stack

- Blazor WebAssembly
- .NET 10
- C#
- HTML / CSS
- JSON
- Azure Static Web Apps
- GitHub Actions

## Architecture

The solution uses a lightweight static architecture.

### Frontend

A Blazor WebAssembly application handles the user interface, navigation,
localization and presentation of CV content.

### Data

CV content is stored in a local JSON file and loaded through a data service
when the application starts.

Localized content is stored in both English and Swedish and displayed
according to the language selected by the user.

### Shared

Shared models define the structure of the CV data used by the frontend.

## Deployment

The application is deployed to Azure Static Web Apps through GitHub Actions.

Changes pushed to the production branch are automatically built and deployed
through the configured CI/CD workflow.

The production site is available at:

www.martinahalldin.se

## Project Structure

Martinas CV page/
├── Martinas CV page/          # Blazor WebAssembly frontend
├── Martina_CV_page.Shared/    # Shared models
├── .github/workflows/         # CI/CD
└── Martina CV page.slnx

## Status

The application is functional and deployed.

The current version includes bilingual content, responsive design,
custom styling and automated Azure deployment.

## About

This project is both my personal CV and a practical software development
project.

It reflects my transition from more than ten years in IT operations and
technical support into cloud and software development, while giving me a
place to demonstrate the technologies, projects and skills I am developing
along the way.