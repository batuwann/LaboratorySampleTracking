# Laboratory Sample Analysis and Result Tracking System

## Project Description

This project is a web application for companies that want to send food, water, and soil samples to a laboratory for analysis.

Companies can create analysis requests and follow their sample analysis process. Laboratory experts can update the analysis stages and share measurement results and notes.

## 1. Entity

The main entity is `AnalysisRequest`.

It has the following fields:

- Id
- CompanyName
- SampleName
- SampleType
- SampleDescription
- SamplingDate
- Status
- ResultSummary
- CreatedAt
- UserId

The child entity is `AnalysisUpdate`.

It has the following fields:

- Id
- AnalysisRequestId
- StageName
- MeasurementParameter
- MeasurementValue
- MeasurementUnit
- Note
- CreatedAt
- ExpertId

One analysis request can have many analysis updates.

## 2. Role

The system has two roles:

**Company**
- Can create analysis requests.
- Can view its own requests.
- Cannot view other companies' requests.
- Cannot add measurement results or change request status.

**LabExpert**
- Can view all analysis requests.
- Can accept or reject requests.
- Can update request statuses.
- Can add analysis updates and measurement results.

Each company account can manage its own requests.

## 3. State

An analysis request can have these statuses:

- Pending
- Accepted
- InProgress
- Completed
- Rejected

The normal status flow is:

Pending → Accepted → InProgress → Completed

A request can also move from Pending to Rejected.

A completed or rejected request cannot return to an earlier status.

## 4. Validation and Business Rules

The system has these validation rules:

- CompanyName cannot be empty and must be between 3 and 100 characters.
- SampleName cannot be empty and must be between 3 and 100 characters.
- SampleType must be Food, Water, or Soil.
- SamplingDate cannot be in the future.
- Note cannot be empty and cannot be longer than 500 characters.

Business rule:

Only requests with the InProgress status can receive new analysis updates. If a request has another status, the system returns a BadRequest response.

## 5. Event

The system uses SignalR for real-time updates.

When a lab expert adds a new analysis update or changes a request status, the company can see the update without refreshing the page.

Each analysis request has its own SignalR group. The group name is based on the request ID.

Only the company that owns the request and authorized lab experts can join its group.

## How to Run the Project

After the project files are created, run the application with:

```bash
docker compose up --build
```
