# C3L Module 7 – Discussion Forum

## Overview

The Discussion Forum is a web application developed as part of the C3L Enterprise Learning Management System (LMS). It provides a collaborative space where students and administrators can communicate, share ideas, ask questions, and participate in course-related discussions.

The application integrates with the C3L platform and uses the Module 2 Course Management API to retrieve available courses.

## Features

### Discussion Boards
- View discussion boards associated with courses.
- Create discussion boards (administrator access only).
- Organize discussions by course.
- View board descriptions and creation dates.

### Topics and Discussions
- Create topics within discussion boards.
- View topics and their descriptions.
- Participate in course discussions.
- Associate topics with their creators.

### Replies and Threaded Discussions
- Reply to discussion topics.
- Support threaded replies and nested conversations.
- Edit and delete replies.
- Maintain creator information for replies.

### User Authentication and Authorization
- Integrate with the C3L Identity Module.
- Support administrator and student roles.
- Restrict discussion board creation to administrators.
- Associate discussion content with user identities.

### Course Integration
- Retrieve courses from the C3L Module 2 Course Management API.
- Display available courses dynamically.
- Associate discussion boards with their corresponding course IDs.

## Technologies Used

| Category | Technology |
|---|---|
| Backend | ASP.NET Core |
| Programming Language | C# |
| Frontend | HTML, CSS, JavaScript |
| UI Framework | Bootstrap |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Authentication | C3L Identity Module |
| API Integration | REST API, HttpClient |
| API Documentation | Swagger / OpenAPI |
| Containerization | Docker |
| Testing | xUnit |

## Project Architecture

The Discussion Forum communicates with other C3L modules through API integration.

- **Module 1 – Identity and Users:** Provides user identity and authentication integration.
- **Module 2 – Course Management:** Supplies course information for discussion board organization.
- **Module 7 – Discussion Forum:** Manages discussion boards, topics, replies, and threaded conversations.

## Database Structure

The application uses Microsoft SQL Server with Entity Framework Core.

Main entities include:

- **DiscussionBoard:** Stores discussion board information and associated course IDs.
- **Topic:** Stores discussion topics and links them to discussion boards.
- **Reply:** Stores replies and supports parent-child relationships for threaded conversations.

Entity Framework Core migrations are used to manage database schema changes.

## Running the Application

### Prerequisites

- .NET SDK
- Docker Desktop
- Microsoft SQL Server (or the configured SQL Server Docker container)
- C3L application running with the required Identity and Course Management modules

### Start Using Docker

From the project directory, run:

```bash
docker compose up -d --build
```

The Discussion Forum web application is configured to use:

```text
http://localhost:30707
```

The application also requires the configured SQL Server database and the relevant C3L API services to be accessible.

### Course API

The application retrieves course information from the Module 2 API:

```text
http://localhost:3000/02-courses/api/courses
```

## Testing

The project includes automated tests for application functionality and model validation using xUnit.

Testing covers areas such as:

- Discussion board validation.
- Required fields and input length restrictions.
- Course ID validation.
- Discussion board creation and database persistence.

## Future Improvements

- Enhanced discussion moderation.
- Improved search and filtering.
- Notifications for new replies.
- Additional discussion management features.
- Improved integration with other C3L LMS modules.

## Project Information

**Project:** C3L Enterprise LMS – Module 7 Discussion Forum  
**Framework:** ASP.NET Core  
**Repository:** DiscussionForum  
**Purpose:** Course-based collaboration and threaded discussions within the C3L learning management platform.
