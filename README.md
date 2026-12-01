# Educational Institute App

## Overview

This is an app that supports lifelong learning for senior citizens 

## Planning

### Status Indicators

🔷= on hold ➡️= in progress ✅= done

### User stories

-- Course --
- Create a Course
- View a list of Course
- View Course
- Update a Course
- Delete a Course

-- Class --
- Create a draft class
- Publish an class
- Delete a class
- Cancel a class
- View a list of classes 
- Update a class
- Update a published event (enrolled members get notified)

### Iterations

#### Iteration 01

__Story:__ View a list of Courses 

__Engineering Tasks:__

- Mobile App
  - ➡️ Create screens
  - ➡️ Test on Emulator
  - Display list of Courses 
  - Design Courses list table 
  - Create dummy data (no API yet)
  - Create `CoursesService` (basic CRUD functions for Courses)
- Web API
  - ✅ Create API endpoint (GET: /api/events)
  - ✅ Create dummy data (no database yet)
  - ✅ Create Course service 
  - ✅ Create Course controller
  - ✅ Test API for Courses
  - ✅ Connect Database
  - ✅ Test Database connection for Courses

  

__Story:__ View a list of classes (indicates if in draft or published)

__Engineering Tasks:__

- Mobile App
  - Design card for individual class
  - Display list of classes (each class is a card)
  - Create dummy data (no API yet)
  - Create `ClassesService` (basic CRUD functions for Classes)
- Web API
  - ✅ Create Class service
  - ✅ Create Class controller
  - ✅ Test API for Classes 
  - ✅ Connect Database
  - ✅ Test Database connection for Classes 
