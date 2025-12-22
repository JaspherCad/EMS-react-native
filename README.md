# EMS Dispatcher Mobile App

Hey there! We are **'THE IRREGULARS'** from Technological Institute of the Philippines, and welcome to the EMS Dispatcher system. This is an MVP of emergency medical services dispatch management solution that helps coordinate ambulance responses, track real-time locations, and optimize hospital assignments.

The mobile app is built with [Expo](https://expo.dev) and **'React Native + AspNetCore for Backend technology + FastAPI for integration with Custom Machine Learning'** giving dispatchers and EMS operators the power to manage emergencies right from their phones.


## Quick Demo

Check out this video to see the app in action:

# [Watch the Demo on YouTube](https://www.youtube.com/watch?v=S75k22XZUV0)

# [![EMS Dispatcher App Demo](https://img.youtube.com/vi/S75k22XZUV0/0.jpg)](https://www.youtube.com/watch?v=S75k22XZUV0)


## What Does This App Do?

This is a real-time EMS dispatch management system that connects dispatchers, EMS bases, drivers, and hospitals. Here's what it handles:

- **Emergency Dispatch Management**: Create and manage emergency calls with patient details, locations, and priority levels
- **Real-Time Tracking**: Monitor ambulance locations and dispatch status updates in real-time using SignalR
- **Smart Hospital Routing**: Integration with a Python FastAPI backend that uses machine learning to predict the best hospital based on patient conditions and traffic data
- **Driver Management**: Assign drivers to dispatches, track their availability, and monitor their active status
- **Multi-Role Support**: Different interfaces for Dispatchers, EMS Operators, Drivers, and Admins
- **User Session Tracking**: Keep tabs on who's online and active in the system





## 🏗️ System Architecture

This project has three main components:

1. **Frontend (React Native/Expo)** - The mobile app you're looking at right now
2. **Backend API (ASP.NET Core)** - Handles authentication, dispatch management, and real-time updates via SignalR
3. **ML Service (Python FastAPI)** - Provides intelligent hospital prediction and route optimization

## Getting Started

To run the complete system, you'll need to start both the backend API and the frontend app. Here's how:

### Prerequisites

Make sure you have these installed:
- **Node.js** (version 20+ recommended) - Check with `node -v`
- **npm** or **yarn** - Check with `npm -v` or `yarn -v`
- **.NET 8 SDK** - For running the ASP.NET backend
- **PostgreSQL** - Database for the backend
- **Python 3.8+** - For the FastAPI service (optional, for ML features)

### Step 1: Start the Backend API (ASP.NET Core)

First, let's get the backend running:

1. Navigate to the backend directory:
   ```bash
   cd "AspNetApiProject"
   ```

2. Update the database connection string in `appsettings.json` with your PostgreSQL credentials

3. Run the database migrations:
   ```bash
   dotnet ef database update
   ```

4. Start the backend server:
   ```bash
   dotnet run
   ```

The backend API should now be running on `https://localhost:7138` (or check your console for the exact port).

### Step 2: Start the Python FastAPI Service (Optional)

If you want the ML-powered hospital prediction feature:

1. Navigate to the Python API directory:
   ```bash
   cd "EMS-CS-302"
   ```

2. Create and activate a virtual environment (recommended):
   ```bash
   python -m venv venv
   .\venv\Scripts\activate  # On Windows
   ```

3. Install the required packages:
   ```bash
   pip install -r requirements.txt
   ```

4. Start the FastAPI server:
   ```bash
   python api.py
   ```

The Python API will run on `http://localhost:8000`

### Step 3: Start the Frontend App (React Native)

Now let's fire up the mobile app:

1. Navigate to the frontend directory:
   ```bash
   cd "frontendems"
   ```

2. Install all dependencies:
   ```bash
   npm install
   ```

3. Start the Expo development server:
   ```bash
   npx expo start
   ```

4. Run the app on your preferred platform:
   - Press `a` for Android emulator
   - Press `i` for iOS simulator (Mac only)
   - Scan the QR code with the Expo Go app on your phone

That's it! The app will connect to the backend API and you're ready to start managing dispatches.

## App Structure

The main code lives in the `app` directory. This project uses [file-based routing](https://docs.expo.dev/router/introduction), so the folder structure in `app` directly maps to your app's navigation:

- `app/(auth)` - Login and authentication screens
- `app/(tabs)` - Main app screens for different user roles
- `components/` - Reusable UI components
- `contexts/` - React contexts for state management (AuthContext, etc.)
- `services/` - API communication and SignalR hub connections
- `types/` - TypeScript type definitions

## User Roles

The system supports four different user roles, each with their own permissions:

- **Admin**: Full system access and user management
- **Dispatcher**: Create and manage emergency dispatches
- **EMS Operator**: (WAS NOT DONE) Monitor and update dispatch status from EMS bases
- **Driver**: View assigned dispatches and update their status

## Tech Stack

**Frontend:**
- React Native with Expo
- TypeScript
- Expo Router for navigation
- SignalR for real-time updates
- React Context for state management

**Backend:**
- ASP.NET Core 8 Web API
- Entity Framework Core with PostgreSQL
- SignalR for real-time communication
- JWT Authentication
- Identity Framework for user management

**ML Service:**
- Python FastAPI
- Machine learning models for hospital prediction
- Route optimization algorithms









## Tips for Development

- The backend needs to be running before you start the frontend
- Make sure your API endpoints in the frontend match your backend URLs
- SignalR connections are established automatically when you log in
- Check the console logs if you run into connection issues
- The app has detailed comments throughout the code to help you understand what's happening







## 💬 Need Help?

Chat me sa FB!




backend: fast api
frontend: react native

-
-
-
-
-
-

⚠️ FOR BACKEND: ALWAYS CREATE YOUR OWN .env....
⚠️ IF YOU KNOW HOW TO CREATE .env   then create.. youtube niyo nalang.
⚠️ <img width="839" height="92" alt="image" src="https://github.com/user-attachments/assets/a8ac8a96-5ed1-4d97-90ac-6568ec9b6c78" />
⚠️ yan yung kulay green.. if naka activate na
> go to cd .\EMS-CS-302\
type: pip install -r requirements. txt   ( to install required library)
-
-
-
1️⃣ **to test backend: **
> check proper working directory:
> <img width="850" height="364" alt="image" src="https://github.com/user-attachments/assets/13a4e83e-8d6d-4b82-8a6a-039d5b756a39" />
> type:     cd .\EMS-CS-302\
> type:     python api.py
run in terminal

use postman then:... or curl... i suggest learn postman to test BACKEND RESPONSE.
then:
http://localhost:8000/get-all-maps

if all goods, then do the FRONTEND na.
⚠️ IF WARNING ERROR: go back to top.. haha install niyo reqs.
-
-
-
-
-
-
-
-
SCROLL DOWN FOR FRONTEND
-
-
-
-
-
-
-
-
-
-
-
-
-
-
-
-



**FRONTEND** learn basic react native if wala exp.
Prerequisites
Node.js (20+ recommended). Check: node -v
npm or yarn: npm -v / yarn -v
Git (to clone repo)

1: go to frontendEms
<img width="965" height="329" alt="image" src="https://github.com/user-attachments/assets/092a9182-22c2-4f8b-9a54-2bc8e0573682" />

2: npm install

3: npx expo start

ayun langggg. ma gegets niyo code if may basic knowledge kayo sa react/react native. may mga commetns naman. overall paldo na










