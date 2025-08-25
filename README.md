# Student Management System - Full Stack Application

A comprehensive student data management system consisting of:
1. **Backend API** built with ASP.NET Core
2. **Console Client Application** for system interaction

## 📋 Overview

This system provides a complete solution for managing student data through a RESTful API and a client application to interact with it. The system features a three-layer architecture (3-Tier Architecture) with clear separation of responsibilities.

![.NET 8.0](https://img.shields.io/badge/.NET-8.0-purple)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-8.0-blue)
![SQL Server](https://img.shields.io/badge/SQL_Server-2022-red)
![C#](https://img.shields.io/badge/C%23-12.0-green)

## 🏗️ System Architecture

### Backend API (`StudentWebAPI`)
- **Technologies**: ASP.NET Core, SQL Server, Stored Procedures
- **Architecture**: 3-Tier Architecture (Presentation, Business, Data Access)
- **Features**:
  - Complete CRUD operations for students
  - Retrieve passed students
  - Calculate average grades
  - DTOs for data transfer
  - Advanced error handling

### Console Client Application (`StudentClientSide`)
- **Technologies**: .NET Console Application, HttpClient
- **Features**:
  - Interactive command-line interface
  - Full connectivity with all API endpoints
  - Input data validation
  - Colorful and user-friendly experience

## 🎯 Client Application Features

- **Intuitive UI** with interactive main menu
- **Input validation** for user data
- **Color-coded responses** for different actions (success, warning, error)
- **Error handling** with clear user messages
- **Full support** for all student management operations

## 🌟 Key Features
- Clean separation of concerns
- High maintainability
- Scalable architecture
- Secure database interactions via stored procedures
- Enhanced user experience in client application
