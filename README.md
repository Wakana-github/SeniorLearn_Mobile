# Event Manager App

## Overview

This is an app that supports lifelong learning for senior citizens 

## Planning

### Status Indicators

🔷= on hold ➡️= in progress ✅= done

### User stories

-- Member --
- Create a member
- View a list of members 
- View member
- Update a class
- Delete a class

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

__Story:__ View a list of members 

__Engineering Tasks:__

- Mobile App
  - Display list of members 
  - Design member list table 
  - Create dummy data (no API yet)
  - Create `eventApiService` (abstraction for fetching members)
- Web API
  - ✅ Create API endpoint (GET: /api/events)
  - ✅ Create dummy data (no database yet)

__Story:__ View a list of classes (indicates if in draft or published)

__Engineering Tasks:__

- Mobile App
  - Design card for individual class
  - Display list of classes (each class is a card)
  - Create dummy data (no API yet)
  - Create `eventApiService` (abstraction for fetching classes)
- Web API
  - Create API endpoint (GET: /api/events)
  - Create dummy data (no database yet)
