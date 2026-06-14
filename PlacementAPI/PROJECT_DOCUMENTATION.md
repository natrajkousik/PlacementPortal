# Placement Preparation Platform

## 1. Project Overview
A placement preparation platform designed for students to discover interview experiences, access curated resources and guidelines, participate in a Q&A forum, and upgrade to a premium subscription for exclusive content.

This project uses:
- ASP.NET Core 10 Minimal API
- PostgreSQL database
- JWT authentication
- Razorpay payment integration for premium access
- Entity Framework Core for data modeling

## 2. Problem Statement
Students preparing for campus placements often need:
- real interview experiences from peers
- structured resources and resume/interview guidance
- a collaborative Q&A forum
- affordable premium content for deeper preparation

The backend must provide secure user authentication, persistent content storage, premium gating, and payment support through Razorpay.

## 3. Goals
### Primary Goals
- Build an API backend for placement-prep content
- Support user registration, login, and authorization
- Store and retrieve interview experiences, resources, guidelines, and forum content
- Gate premium content behind a paid subscription
- Integrate Razorpay to create orders and verify payments

### Secondary Goals
- Make the API consumable by a React frontend or any client
- Use PostgreSQL for reliable data persistence
- Provide seed/test tooling for local development
- Use OpenAPI/Swagger for endpoint discovery

## 4. User Stories
### 4.1 Authentication
- As a student, I want to register with email and password so I can create an account.
- As a student, I want to log in and receive a JWT token so I can access protected features.
- As a student, I want my session to remain secure so only authenticated users can post content.

### 4.2 Interview Experiences
- As a student, I want to browse interview experiences by company, role, and difficulty.
- As a student, I want to submit my interview experience so others can learn from it.
- As a paid student, I want access to premium experiences that are not freely available.

### 4.3 Resources
- As a student, I want to browse curated resources for placement prep.
- As a student, I want to add a new resource with title, type, URL, and category.
- As a paid student, I want access to premium resources.

### 4.4 Guidelines
- As a student, I want to read placement and resume tips organized by category.
- As a student, I want premium guidelines when I subscribe.

### 4.5 Q&A Forum
- As a student, I want to ask questions about placement preparation.
- As a student, I want to answer others’ questions to share knowledge.
- As a student, I want to view a question and its answers in one place.

### 4.6 Subscription & Payments
- As a student, I want to upgrade to premium using Razorpay.
- As a student, I want the system to verify my payment securely.
- As a paid student, I want to see my subscription status and expiry date.

## 5. Data Model
### 5.1 Entities
#### User
- `Id` (GUID)
- `Email` (string)
- `PasswordHash` (string)
- `Name` (string)
- `IsAdmin` (bool)
- `CreatedAt` (DateTime)
- Relationships: experiences, questions

#### InterviewExperience
- `Id` (GUID)
- `UserId` (GUID)
- `Company` (string)
- `Role` (string)
- `Difficulty` (string)
- `Description` (string)
- `Salary` (decimal?)
- `IsPremium` (bool)
- `CreatedAt` (DateTime)

#### Resource
- `Id` (GUID)
- `Title` (string)
- `Description` (string)
- `Type` (string)
- `Url` (string)
- `Category` (string)
- `IsPremium` (bool)
- `UploadedAt` (DateTime)

#### Guideline
- `Id` (GUID)
- `Title` (string)
- `Content` (string)
- `Category` (string)
- `IsPremium` (bool)

#### Question
- `Id` (GUID)
- `UserId` (GUID)
- `Title` (string)
- `Description` (string)
- `CreatedAt` (DateTime)
- Relationships: answers

#### Answer
- `Id` (GUID)
- `QuestionId` (GUID)
- `UserId` (GUID)
- `Content` (string)
- `IsAccepted` (bool)
- `CreatedAt` (DateTime)

#### Bookmark
- `Id` (GUID)
- `UserId` (GUID)
- `ResourceId` (GUID?)
- `ExperienceId` (GUID?)
- `CreatedAt` (DateTime)

#### Subscription
- `Id` (GUID)
- `UserId` (GUID)
- `RazorpayOrderId` (string)
- `RazorpayPaymentId` (string?)
- `RazorpaySignature` (string?)
- `AmountPaisa` (long)
- `SubscriptionStartDate` (DateTime)
- `SubscriptionEndDate` (DateTime?)
- `Status` (string)
- `CreatedAt` (DateTime)

#### PremiumFeatureAccess
- `Id` (GUID)
- `UserId` (GUID)
- `ExperiencesViewedCount` (int)
- `LastResetDate` (DateTime)

## 6. API Endpoints
### 6.1 Health
- `GET /health`
  - Returns service status

### 6.2 Authentication
- `POST /auth/register`
  - Request: `{ email, password, name }`
  - Response: `{ token, userId }`
- `POST /auth/login`
  - Request: `{ email, password }`
  - Response: `{ token, userId }`

### 6.3 Interview Experiences
- `GET /interview-experiences`
  - Query: `company`, `role`, `difficulty`
- `POST /interview-experiences`
  - Protected route
  - Request: `{ company, role, difficulty, description, salary, isPremium }`

### 6.4 Resources
- `GET /resources`
  - Query: `category`, `type`
- `POST /resources`
  - Protected route
  - Request: `{ title, description, type, url, category, isPremium }`

### 6.5 Guidelines
- `GET /guidelines`
  - Query: `category`
- `POST /guidelines`
  - Protected route
  - Request: `{ title, content, category, isPremium }`

### 6.6 Forum
- `GET /forum/questions`
- `POST /forum/questions`
  - Protected route
  - Request: `{ title, description }`
- `GET /forum/questions/{id}`
- `POST /forum/questions/{id}/answers`
  - Protected route
  - Request: `{ content }`

### 6.7 Subscriptions
- `GET /subscription/status`
  - Protected route
  - Response: `{ isPaid, subscriptionEnd }`

## 7. Architecture & Technology Stack
### Backend
- ASP.NET Core Minimal API for lightweight endpoint handling
- JWT authentication for API security
- EF Core with PostgreSQL for data persistence
- CORS allowing frontend access
- Swagger/OpenAPI for API exploration

### Payments
- Razorpay order creation and payment verification
- Subscription record stored in PostgreSQL
- Premium gating logic based on active subscription status

## 8. Development Notes
- The backend currently uses `PlacementDbContext` with schema migration support via EF Core
- `appsettings.json` stores PostgreSQL connection string
- Local testing can use a seed script to verify auth and protected routes
- Protect premium content by checking user subscription state before allowing access

## 9. Next Steps
- Add frontend React app to consume the API
- Create admin controls for resources/guidelines
- Add a subscription management dashboard
- Add seed data and additional sample content
- Add richer premium paywall rules and analytics
