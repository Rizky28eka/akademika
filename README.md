<div align="right">

**English** · [Bahasa Indonesia](README.id.md)

</div>

# Akademika: academic system with clash-free scheduling, course enrolment, grades and report cards

[![.NET](https://img.shields.io/badge/.NET-512BD4?style=flat-square&logo=dotnet&logoColor=white)](#tech-stack)
[![Blazor](https://img.shields.io/badge/Blazor-512BD4?style=flat-square&logo=blazor&logoColor=white)](#tech-stack)
[![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white)](#tech-stack)

Akademika manages the academics of one school or small campus: curriculum, clash-free scheduling, course enrolment (KRS), grades and transcripts, attendance and report cards. Admins build the curriculum and classes, a solver produces a timetable without clashes, students enrol with rule validation, lecturers enter attendance and grades, and the system computes GPA, transcripts and report cards.

**Product form:** a .NET web application used in a browser on the campus network, with a full thesis documentation pack. It is built for one institution or one thesis defence, not as a shared service for many institutions.

## Table of contents

- [Background](#background)
- [Roles and permissions](#roles-and-permissions)
- [Features](#features)
- [Benefits](#benefits)
- [Design reference](#design-reference)
- [Architecture](#architecture)
- [Tech stack](#tech-stack)
- [Data model](#data-model)
- [Key flows](#key-flows)
- [Security and reliability](#security-and-reliability)
- [Testing](#testing)
- [Development phases](#development-phases)
- [Customization](#customization)
- [Status](#status)
- [Getting started](#getting-started)
- [Author](#author)

## Background

Students need a substantial application with a clear algorithmic problem. Small institutions build timetables in spreadsheets: lecturers or rooms clash, enrolments exceed the credit limit, and grades are hard to turn into a correct transcript.

Timetabling is a classic constraint-satisfaction problem, and academic rules (prerequisites, credit limits, grade weighting) give plenty to design and test. The hard parts are the rules, not the forms: a lecturer cannot be in two rooms at once, a student cannot enrol in a course whose prerequisite is not passed, a grade cannot change silently after it is locked, and a transcript must be reproducible from the stored grades.

## Roles and permissions

One institution per installation, not multi-tenant. Roles are access control inside one institution, enforced on the server. Hiding a menu in the app is never the control. A lecturer's rights are further limited to their own classes, and a student's to their own records.

| Role | Who | Can | Cannot |
| --- | --- | --- | --- |
| **Academic admin** | Academic office staff | Manage programmes, courses, prerequisites, academic years and semesters, rooms, lecturers, classes and quotas, the grade scale and credit rules; run and publish the timetable; open and close enrolment periods; unlock a closed semester or a locked grade with a reason; manage users; read the audit log | Enter grades or attendance for a class; approve a student's enrolment as advisor; edit or delete the audit log |
| **Lecturer** | Teaching staff | See their own classes and timetable; take attendance and mark cancelled meetings; enter grade components and grades for their own classes before the lock; request a correction after the lock with a reason; state time preferences | See or edit other lecturers' classes; change the grade scale; unlock a locked grade themselves |
| **Academic advisor** | A lecturer assigned to a group of students | See the advised students' enrolments, grades and attendance; approve or reject an enrolment with a note; write the advisor's note on a report card | Approve an enrolment of a student they do not advise; enter grades for a class they do not teach |
| **Student** | Enrolled students | See their own profile, schedule, enrolment, grades, attendance, transcript and report card; enrol, change and cancel within the periods | See other students' data; change grades or attendance; enrol outside the enrolment period or beyond the credit limit |
| **Leadership** | Head of institution or programme | View dashboards, reports and transcripts across programmes (read only) | Change any data |
| **Public verifier** (no login) | Anyone with a transcript | Check a transcript's verification code and see whether it matches an issued document | See grades; the page shows only the student's name, the issue date and a valid or invalid result |

Sensitive actions (unlocking a semester, unlocking or correcting a grade, publishing a timetable over a running semester, changing the grade scale, issuing a transcript) are always written to the audit log with who, what, why and when.

## Features

**Curriculum and master data**
- Study programmes, courses with credits, semester and prerequisites (one or many, with cycle checks).
- A prerequisite can require a minimum grade, not only "passed"; the check uses the student's best result under the repeat policy.
- A course version per curriculum: students keep the curriculum of their entry year, so a later curriculum change does not rewrite their requirements.
- Academic years and semesters with a status (planned, running, closed); closed semester data cannot change without a marked unlock.
- Lecturers, rooms (capacity, type such as lecture room or laboratory) and classes with a quota; a class may have several lecturers (team teaching) with a share each.
- Student import from CSV with a preview, row validation and a failed-rows report; re-importing does not create duplicates (the student number is the key).

**Clash-free scheduling**
- Hard constraints: a lecturer, room or student group cannot be double-booked in the same slot; room capacity and room type are respected; a class is placed inside the teaching days and hours of the calendar; sessions of one class that must be consecutive stay consecutive.
- Soft constraints: lecturer time preferences, gaps between sessions, day spread and a limit on sessions per day, each weighted from configuration.
- Fixed placements: some classes can be pinned to a slot or room before solving, and the solver works around them.
- The solver uses constraint programming and explains a failure (which constraints collide, for example "lecturer X has 14 hours of classes but only 12 free slots") when no solution exists.
- Solving runs in the background with a time limit and can be cancelled; the best solution found so far is kept if the limit is reached, and marked as non-optimal.
- Manual edits are still validated; a change that breaks a hard constraint is rejected with the reason. A published timetable can only be changed through an edit that is validated and written to the audit log, and affected students and lecturers are notified.

**Course enrolment (KRS)**
- An enrolment period with a deadline; a credit limit based on the previous semester's GPA (a table from configuration).
- Validates prerequisites, class quota and clashes in the student's own schedule; a full class offers a waiting list, and a freed seat goes to the first student in the list whose enrolment is still valid.
- Academic-advisor approval, changes during the change window, and cancellation with a trail.
- The last seat of a class is allocated atomically: two students submitting at the same moment never both get it.
- A student with outstanding holds (for example an unconfirmed administrative status) cannot submit; the holds are set by the academic admin, not computed here.

**Grades and transcripts**
- Weighted components (assignment, midterm, final) converted to letter and grade points from a configured table; weights must sum to 100 before a class can be graded.
- Grades lock after a deadline; corrections after the lock only by a request with a reason and approval.
- Semester GPA, cumulative GPA and a PDF transcript with a verification code; repeated courses use the policy (best or latest).
- Incomplete grades (an "E" for not yet complete) are kept apart from failed grades and excluded from the GPA until resolved.
- A transcript is reproducible: it records which grade versions it used, so reissuing the same transcript later gives the same numbers unless a correction was approved.

**Attendance and report cards**
- Attendance per meeting (present, excused, sick, absent) with a percentage summary and a minimum to sit the exam.
- A semester report card per student with grades, attendance and the advisor's note; PDF print.
- Meetings that did not take place are marked so they do not count in the attendance denominator.
- Attendance can be corrected by the lecturer within a window; after that only with an unlock and a reason.

**Administration and modules**
- Users and roles, with the lecturer and student accounts linked to their records.
- A chained or append-only audit log of unlocks, grade corrections, timetable publishing and transcript issuing.
- Email notifications (enrolment decisions, timetable changes, grade lock reminders); email can be switched off by configuration.
- Reports: enrolment fill per class, grade-entry completeness per lecturer and programme, students under the minimum attendance, students near the credit limit; CSV and PDF export.

**Roles in one business:** academic admin, lecturer, academic advisor, student and leadership (view only). One client per installation, not multi-tenant.

**Thesis documentation pack:** requirements specification, ERD, use cases, KRS activity diagram, scheduling constraint model, solver timing results and test cases.

## Benefits

**For the student (thesis author):** an application with a measurable algorithmic core and complete documentation for the defence.

**For the client:** clash-free timetables, orderly enrolment and correct transcripts.

**For end users:** lecturers and students see schedule, grades and attendance in one place.

## Design reference

Follows `../../refrensi-design/web/dashboard/dashboard-veltrix-business-overview.png`. What the image shows: a teal gradient sidebar with menu groups (Menu, Finance, Tools) and a white active item, a greeting at the top with a bell icon, search and a teal button, three pastel number cards (cyan, blue, pink) with mini charts, a balance card, a line chart with a tooltip, a transaction table and a goals list with progress bars. What is borrowed here: an academic dashboard with pastel number cards (students, enrolments filled, grades missing), a grade-entry progress chart per programme, a schedule table and progress bars for grade completeness. A style reference, not a copy.

## Architecture

```mermaid
flowchart LR
    A["Blazor Server"] --> B["ASP.NET Core"]
    B --> C[("SQL Server Express")]
    B --> D["Curriculum, KRS, grades, attendance modules"]
    B --> E["Scheduling service<br/>OR-Tools CP-SAT in a hosted service"]
    B --> F["QuestPDF<br/>transcripts, report cards"]
    B --> G["Email adapter"]
    H["Public transcript check"] --> B
```

## Tech stack

The users are academic staff and lecturers on laptops inside the campus network, and students through a browser. A stable internal network suits Blazor Server (persistent connection), and Windows-based institutions favour SQL Server.

| Layer | Technology | Why |
| --- | --- | --- |
| UI | Blazor Server | One language (C#) on client and server; fast table and form interaction on a campus network. |
| Backend | ASP.NET Core 9 | Mature dependency injection, validation and policy-based authorization. |
| Database | SQL Server Express, one database per order | Common in Windows institutions; free for small loads. Not multi-tenant. |
| ORM and migrations | Entity Framework Core | A tracked, repeatable schema. |
| Scheduling | Google OR-Tools CP-SAT | A mature constraint solver for hard and soft constraints. |
| Documents | QuestPDF | PDF transcripts and report cards from code. |
| Background jobs | ASP.NET Core hosted service | Timetable generation runs in the background without blocking users. |
| Integration | Email through an adapter | Can be switched off by configuration. |

Versions in the skeleton: .NET SDK 9.0 (installed with Homebrew `dotnet@9`), ASP.NET Core 9, Entity Framework Core 9 (SQL Server provider), xUnit for tests. OR-Tools and QuestPDF are listed in the stack but are not yet referenced by the projects.

## Data model

StudyProgramme, Course, Prerequisite, Curriculum, AcademicYear, Semester, Class, Lecturer, Room, TimeSlot, Schedule, Student, Enrolment, EnrolmentDetail, WaitingListEntry, Meeting, Attendance, GradeComponent, Grade, GradeScale, Transcript, User, Role, AuditLog.

No entity exists in the code yet; the data model above is the plan.

## Key flows

- **Enrolment:** `drafted`, `submitted`, `approved by advisor`, `final`; branches `rejected` (fix and resubmit) and `cancelled`; a full class puts the line on the `waiting list`.
- **Schedule:** `draft`, `solved`, `reviewed`, `published`, with a `no solution` branch (constraint report) and a `time limit reached` branch (best found, marked non-optimal).
- **Grades:** `entered`, `locked`, `correction requested`, `approved` or `rejected`.
- **Semester:** `planned`, `running`, `closed`; a reopening is an audited unlock.
- **Transcript:** request, compute from grade versions, render PDF with a verification code, issue, record in the audit log; the public check compares the code to the issued record.

## Security and reliability

- A lecturer only enters grades and attendance for their own classes; a student only sees their own data; an advisor only sees advised students; checked on the server.
- Locked grades; later changes are written to the audit log with a reason.
- Timetable generation runs in the background with a time limit and can be cancelled; the previous result stays safe.
- Transcripts carry a verification code; daily backup with a restore test.
- Passwords are hashed by ASP.NET Core Identity's hasher; repeated failed sign-ins lock the account for a while.
- Enrolment seats are allocated inside a transaction, so concurrent submissions cannot oversell a class.
- Secrets (connection string, email credentials) live only in server configuration; the repository has `.env.example` without values.

## Testing

Unit tests for semester GPA, cumulative GPA, grade conversion and the credit limit; solver tests on small data with known answers and on large data for solve time; a no-solution case; concurrency test of enrolment on an almost-full class; chained prerequisites and cycles; cross-role access; documented test cases for the defence.

What exists now: one xUnit test project with a smoke test. Nothing else is tested yet.

## Development phases

1. Master data, curriculum and roles.
2. Scheduling with the solver and manual edits.
3. KRS with rule validation.
4. Grades, transcripts, attendance and report cards.

## Customization

Institution name, logo, colours, grade scale, credit limits, scheduling constraint weights, transcript and report-card formats and the academic calendar, through configuration.

## Status

The project skeleton is installed, builds and its tests pass: an ASP.NET Core 9 Blazor Server app (`src/Akademika.Web`) with an Entity Framework Core `DbContext` holding only the audit-log table, and an xUnit project (`tests/Akademika.Tests`) with two tests, plus CI. Features are not implemented yet. There is no migration yet, and the app has never been run against SQL Server (the tests use an in-memory SQLite database for the data layer).

## Getting started

### Requirements

- .NET SDK 9.0 (tested with 9.0.124 installed by `brew install dotnet@9`)
- SQL Server Express 2022 or newer, only for running the app against a real database (not needed for the tests)

### Build and test

```bash
dotnet build
dotnet test                # tested: 2 tests pass
```

### Run

```bash
dotnet run --project src/Akademika.Web   # starts the Blazor Server app; the URL is printed on start
```

Set `ConnectionStrings__Default` (see `.env.example`) to point at SQL Server. Running against SQL Server is not tested here: the build machine has none, and no migration exists yet.

### Deployment and supporting services

Not tested. SQL Server Express is installed by hand on the VPS and the app runs behind a reverse proxy. Containerisation is done by hand on the VPS and is not part of this repository.

## Author

**Rizky Eka Haryadi**  
[GitHub](https://github.com/Rizky28eka) · [LinkedIn](https://www.linkedin.com/in/rizky28eka/) · [Portfolio](https://heyeka.io)
