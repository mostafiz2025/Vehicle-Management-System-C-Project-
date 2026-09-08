# 🚘 Vehicle Management System (VMS)

A comprehensive desktop enterprise solution designed to streamline fleet logistics, rental reservations, driver rostering, and financial settlement. Built on **C# .NET Windows Forms** inside **Visual Studio**, the system delivers an end-to-end management pipeline for transport administrators, operation agents, drivers, and consumers.

---

## 📌 Table of Contents
- [Project Overview](#-project-overview)
- [Key Features](#-key-features)
- [Functional Modules & Architecture](#-functional-modules--architecture)
- [Digital Payment & Billing System](#-digital-payment--billing-system)
- [Visual Asset Mapping](#-visual-asset-mapping)
- [Database & State Management](#-database--state-management)
- [Technology Stack](#-technology-stack)
- [Repository Hierarchy](#-repository-hierarchy)
- [Setup & Deployment Guide](#-setup--deployment-guide)
- [Core Engineering Contributions](#-core-engineering-contributions)

---

## 📖 Project Overview

The **Vehicle Management System (VMS)** eliminates manual logbooks, scattered paperwork, and human scheduling errors by centralizing vehicle operations into an integrated graphical workspace.

The system handles:
* Rapid dispatch and on-demand vehicle booking.
* Complete lifecycle management of fleet inventory (maintenance, rented status, ready status).
* Strict audit trails for drivers, employees, and customer profiles.
* Multi-channel transaction tracking covering instant digital wallets and cash settlement.

---

## 🌟 Key Features

### 1. 🔐 Role-Based Access Control (RBAC)
* **Dedicated Gateways:** Distinct, authenticated entry points for Administrators, Operational Staff, Drivers, and Customers.
* **Credential Protection:** Session verification to prevent unauthorized parameter tampering across screens.
* **Profile Overviews:** Dynamic views displaying contact data, active bookings, licenses, and employment credentials.

### 2. 🚙 Fleet Lifecycle & Catalog Management
* **Class-Based Grouping:** Categorization across standard sedans, luxury transport, family vans, microbuses, and commercial utility haulers.
* **Status Monitoring:** Dynamic tagging of vehicle state: `Available`, `Booked / In-Transit`, or `Under Maintenance`.
* **Visual Gallery:** Card-style layout linking specifications (license plate, seating, fuel class, luggage capacity) to vehicle imagery.

### 3. 👨‍✈️ Driver Rostering & Assignment
* **Driver Records:** Database entries storing contact info, license validations, and assigned route history.
* **Smart Assignment:** Automated or administrative binding of active drivers to specific client bookings.
* **Duty Tracking:** Prevents duplicate assignments by locking occupied drivers out of conflicting shifts.

### 4. 📋 Booking, Trip Planning & Metering
* **Reservation Engine:** Point-to-point trip booking with pick-up/drop-off point capture, calendar scheduling, and duration metrics.
* **Fare Calculator:** Logic engine computing estimates based on vehicle tier, distance factors, driver fees, and extra rental days.

### 5. 💳 Dual Settlement Engine (MFS & Direct Cash)
* **Local MFS Gateways:** Integrated mock processing for Bangladesh's leading mobile financial channels (e.g., bKash).
* **Cash-on-Delivery / Terminal Cash:** Manual receipt logging with automatic invoice generation and transaction stamping.

---

## 🏗️ Functional Modules & Architecture

| Module Component | Functional Description |
| :--- | :--- |
| **Authentication & Auth Guard** | User verification, password handling, registration flows, and role redirection. |
| **Central Admin Control Center** | Top-level workspace presenting fleet KPIs, active rental numbers, revenue summaries, and quick navigation. |
| **Vehicle Asset Registry** | CRUD engine supporting the addition of new models, registration updates, status toggles, and asset removals. |
| **Driver Allocation Engine** | Driver profile matching, schedule conflict analysis, and contact dispatch. |
| **Customer Booking Portal** | Client-facing interface to browse fleet models, schedule rentals, and view reservation history. |
| **Billing & Invoicing Panel** | Ledger logging, digital gateway routing, itemized receipt production, and tax/fee computations. |

---

## 💳 Digital Payment & Billing System

The billing engine handles both digital mobile financial services and traditional front-desk payments:

1. **bKash Checkout Terminal:**
   * Specialized UI reflecting national payment interfaces.
   * Input verification for customer wallet numbers, system transaction tokens, and payment PIN masking.
2. **Cash Ledger:**
   * Front-desk cashier mode recording physical cash intake alongside operator timestamps.
3. **Automated Receipt Output:**
   * Aggregates base fare, duration multiplier, platform surcharge, and driver allowance into an exportable receipt.

---

## 🎨 Visual Asset Mapping

The application bundles assets directly within its user-facing forms:

* **Fleet Showcase Graphics:** High-resolution vehicle models (`000.jpg`, `1.jpg`, `2[1].jpg`, `3.jpg`, `4.jpg`, `77.jpg`, `888.jpg`, `999.jpg`, `Ar.jpg`, `Ka.jpg`, `M.jpg`, `MR.jpg`).
* **Profile Avatars & Badges:** Uniform badge and avatar containers (`driver.jpg`, `customerp.jpg`, `dp.jpg`, `ep.jpg`).
* **Payment Brand Identity:** Authentic logos for simulated checkouts (`Bkash.png`, `BkashLogo.jpg`, `Cashlogo.png`).
* **UI Controls & Headers:** Background banners, window headers, and action icons (`home.jpg`, `back.jpg`, `11450177.png`, `OOOOJJ.png`).

---

## 💾 Database & State Management

* **Relational Persistence:** Backed by local relational databases (SQL Server / LocalDB) to maintain referential integrity between trips, drivers, users, and vehicles.
* **Metadata Indexing:** Internal visual cache files (`.vsidx`, `.bin`) optimize fast asset indexing and component compilation inside the Visual Studio build engine.
* **ACID Transactions:** Financial and vehicle reservation updates execute in atomic transactions to prevent double-booking conflicts.

---

## 🛠️ Technology Stack

* **Core Programming Language:** C# (.NET Framework)
* **Desktop Application Framework:** Windows Presentation & Windows Forms (WinForms)
* **IDE & Toolchain:** Microsoft Visual Studio (Community / Professional / Enterprise)
* **Database Interfacing:** ADO.NET / LINQ to SQL / Entity Framework
* **Target OS:** Microsoft Windows (10 / 11, x64 architecture)

---

## 📂 Repository Hierarchy

```text
Vehicle Management System/
├── Vehicle Management System.sln         # Root Visual Studio solution file
├── Vehicle Mangement System/              # Primary project directory
│   ├── Properties/                       # Assembly metadata, resources, settings
│   ├── bin/                              # Release and Debug binary outputs
│   ├── obj/                              # Intermediate build artifacts
│   ├── Forms/                            # Presentation layer (Form classes & designer files)
│   │   ├── LoginForm.cs                  # User and admin credential portal
│   │   ├── DashboardForm.cs              # Primary analytics & operations hub
│   │   ├── FleetManagementForm.cs        # Vehicle inventory grid & controls
│   │   ├── BookingForm.cs                # Reservation workflow form
│   │   ├── DriverAssignmentForm.cs       # Driver roster management
│   │   └── PaymentGatewayForm.cs         # bKash & cash transaction window
│   └── .vs/                              # IDE state and project evaluation cache
└── Assets / Visual Components/           # Embedded image assets & logos
    ├── Bkash.png                         # bKash gateway branding
    ├── Cashlogo.png                      # Direct cash receipt badge
    ├── driver.jpg                        # Driver module avatar
    ├── customerp.jpg                     # Customer identity avatar
    ├── home.jpg                          # Navigation toolbar header
    └── [Fleet Showcase Assets]           # Car showcase graphics (1.jpg, 222.jpg, etc.)
