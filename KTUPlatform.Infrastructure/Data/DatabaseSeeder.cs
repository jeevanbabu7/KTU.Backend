using KTUPlatform.Domain.Entities;
using KTUPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KTUPlatform.Infrastructure.Data;

public static class DatabaseSeeder
{
    public static async Task SeedDataAsync(ApplicationDbContext context)
    {
        // Check if we need to reseed (subjects exist but don't have Branch set)
        var existingSubjects = await context.Subjects.IgnoreQueryFilters().ToListAsync();

        if (existingSubjects.Any())
        {
            // Check if any subjects have null or empty Branch (old data)
            var needsReseed = existingSubjects.Any(s => string.IsNullOrEmpty(s.Branch));

            if (needsReseed)
            {
                // Remove old subjects and reseed with Branch-aware data
                context.Subjects.RemoveRange(existingSubjects);
                await context.SaveChangesAsync();
            }
            else
            {
                // Database already has Branch-aware subjects
                return;
            }
        }

        var subjects = GetKTUSubjects();

        await context.Subjects.AddRangeAsync(subjects);
        await context.SaveChangesAsync();
    }

    private static List<Subject> GetKTUSubjects()
    {
        var subjects = new List<Subject>();

        // Add common subjects (Semesters 1-2)
        subjects.AddRange(GetCommonSubjects());

        // Add branch-specific subjects
        subjects.AddRange(GetCSESubjects());
        subjects.AddRange(GetECESubjects());
        subjects.AddRange(GetMechanicalSubjects());
        subjects.AddRange(GetCivilSubjects());
        subjects.AddRange(GetEEESubjects());

        return subjects;
    }

    private static List<Subject> GetCommonSubjects()
    {
        return new List<Subject>
        {
            // Semester 1
            new Subject
            {
                Id = Guid.NewGuid(),
                Name = "Linear Algebra and Calculus",
                Code = "MAT101",
                Description = "Matrices, Determinants, Systems of Linear Equations, Vector Calculus, Differential Equations",
                Branch = "Common",
                Credits = 4,
                Semester = 1,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Subject
            {
                Id = Guid.NewGuid(),
                Name = "Engineering Physics A",
                Code = "PHY100",
                Description = "Wave Optics, Quantum Mechanics, Crystallography, Semiconductors, Superconductivity",
                Branch = "Common",
                Credits = 3,
                Semester = 1,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Subject
            {
                Id = Guid.NewGuid(),
                Name = "Engineering Chemistry",
                Code = "CHY100",
                Description = "Electrochemistry, Energy Systems, Corrosion, Spectroscopy, Nanomaterials",
                Branch = "Common",
                Credits = 3,
                Semester = 1,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Subject
            {
                Id = Guid.NewGuid(),
                Name = "Engineering Graphics",
                Code = "EST100",
                Description = "Orthographic Projections, Sectional Views, Isometric Projections, AutoCAD",
                Branch = "Common",
                Credits = 4,
                Semester = 1,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Subject
            {
                Id = Guid.NewGuid(),
                Name = "Introduction to Mechanical Engineering",
                Code = "EST110",
                Description = "Basic Mechanical Engineering, Manufacturing Processes, Thermodynamics",
                Branch = "Common",
                Credits = 3,
                Semester = 1,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Subject
            {
                Id = Guid.NewGuid(),
                Name = "Introduction to Civil Engineering",
                Code = "CET100",
                Description = "Basic Civil Engineering, Building Materials, Surveying Fundamentals",
                Branch = "Common",
                Credits = 2,
                Semester = 1,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },

            // Semester 2
            new Subject
            {
                Id = Guid.NewGuid(),
                Name = "Differential Equations and Numerical Methods",
                Code = "MAT102",
                Description = "Ordinary Differential Equations, Partial Differential Equations, Laplace Transforms, Numerical Methods",
                Branch = "Common",
                Credits = 4,
                Semester = 2,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Subject
            {
                Id = Guid.NewGuid(),
                Name = "Engineering Physics B",
                Code = "PHY110",
                Description = "Laser, Fiber Optics, Acoustics, Ultrasonics, Advanced Materials",
                Branch = "Common",
                Credits = 3,
                Semester = 2,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Subject
            {
                Id = Guid.NewGuid(),
                Name = "Life Skills",
                Code = "EST130",
                Description = "Communication Skills, Interpersonal Skills, Professional Ethics",
                Branch = "Common",
                Credits = 2,
                Semester = 2,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Subject
            {
                Id = Guid.NewGuid(),
                Name = "Introduction to Electrical Engineering",
                Code = "EST120",
                Description = "DC & AC Circuits, Electrical Machines, Measuring Instruments",
                Branch = "Common",
                Credits = 3,
                Semester = 2,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Subject
            {
                Id = Guid.NewGuid(),
                Name = "Introduction to Electronics Engineering",
                Code = "ECT101",
                Description = "Semiconductor Devices, Amplifiers, Oscillators, Power Electronics",
                Branch = "Common",
                Credits = 3,
                Semester = 2,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Subject
            {
                Id = Guid.NewGuid(),
                Name = "Introduction to Computing and Problem Solving",
                Code = "EST102",
                Description = "Programming in C, Data Structures, Problem Solving Techniques",
                Branch = "Common",
                Credits = 3,
                Semester = 2,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
        };
    }

    private static List<Subject> GetCSESubjects()
    {
        return new List<Subject>
        {
            // Semester 3
            new Subject { Id = Guid.NewGuid(), Name = "Discrete Mathematical Structures", Code = "MAT201", Description = "Sets, Relations, Functions, Graph Theory, Algebraic Structures", Branch = "Computer Science and Engineering", Credits = 4, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Logic Circuit Design", Code = "CST201", Description = "Boolean Algebra, Combinational & Sequential Circuits, Minimization Techniques", Branch = "Computer Science and Engineering", Credits = 4, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Object Oriented Programming using Java", Code = "CST205", Description = "Java Fundamentals, OOP Concepts, Exception Handling, Collections", Branch = "Computer Science and Engineering", Credits = 3, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Data Structures", Code = "CST203", Description = "Arrays, Linked Lists, Stacks, Queues, Trees, Graphs, Hashing", Branch = "Computer Science and Engineering", Credits = 4, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Computer Organization and Architecture", Code = "CST207", Description = "CPU Design, Memory Organization, I/O Systems, Pipeline Architecture", Branch = "Computer Science and Engineering", Credits = 4, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 4
            new Subject { Id = Guid.NewGuid(), Name = "Graph Theory and Linear Algebra", Code = "MAT202", Description = "Graph Theory, Eigenvalues, Linear Transformations", Branch = "Computer Science and Engineering", Credits = 4, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Operating Systems", Code = "CST202", Description = "Process Management, Memory Management, File Systems, Deadlocks", Branch = "Computer Science and Engineering", Credits = 4, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Database Management Systems", Code = "CST204", Description = "ER Modeling, SQL, Normalization, Transaction Processing, Concurrency", Branch = "Computer Science and Engineering", Credits = 4, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Design and Analysis of Algorithms", Code = "CST206", Description = "Algorithm Design Techniques, Complexity Analysis, NP-Completeness", Branch = "Computer Science and Engineering", Credits = 4, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Microcontroller and Embedded Systems", Code = "CST208", Description = "8051 Architecture, ARM, Embedded C Programming", Branch = "Computer Science and Engineering", Credits = 3, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 5
            new Subject { Id = Guid.NewGuid(), Name = "Theory of Computation", Code = "CST301", Description = "Automata Theory, Formal Languages, Turing Machines, Decidability", Branch = "Computer Science and Engineering", Credits = 4, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Computer Networks", Code = "CST302", Description = "Network Layers, TCP/IP, Routing Algorithms, Network Security", Branch = "Computer Science and Engineering", Credits = 4, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Software Engineering", Code = "CST303", Description = "SDLC Models, Requirements Engineering, Design Patterns, Testing", Branch = "Computer Science and Engineering", Credits = 3, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Application Development using Python", Code = "CST305", Description = "Python Programming, Django Framework, Web Development", Branch = "Computer Science and Engineering", Credits = 3, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Management for Engineers", Code = "MCN301", Description = "Project Management, Organizational Behavior, Financial Management", Branch = "Computer Science and Engineering", Credits = 3, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 6
            new Subject { Id = Guid.NewGuid(), Name = "Compiler Design", Code = "CST304", Description = "Lexical Analysis, Syntax Analysis, Semantic Analysis, Code Generation", Branch = "Computer Science and Engineering", Credits = 4, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Web Programming", Code = "CST306", Description = "HTML5, CSS3, JavaScript, React, Node.js, MongoDB", Branch = "Computer Science and Engineering", Credits = 3, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Machine Learning", Code = "CST307", Description = "Supervised Learning, Neural Networks, Deep Learning, NLP", Branch = "Computer Science and Engineering", Credits = 3, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Computer Graphics and Image Processing", Code = "CST308", Description = "2D & 3D Transformations, Rendering, Image Enhancement", Branch = "Computer Science and Engineering", Credits = 3, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 7
            new Subject { Id = Guid.NewGuid(), Name = "Distributed Computing", Code = "CST401", Description = "Distributed Systems, Cloud Computing, Virtualization, Microservices", Branch = "Computer Science and Engineering", Credits = 3, Semester = 7, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Network Security", Code = "CST402", Description = "Cryptography, Network Attacks, Firewalls, Security Protocols", Branch = "Computer Science and Engineering", Credits = 3, Semester = 7, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Artificial Intelligence", Code = "CST403", Description = "Search Algorithms, Knowledge Representation, Expert Systems", Branch = "Computer Science and Engineering", Credits = 3, Semester = 7, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Mobile Application Development", Code = "CST404", Description = "Android Development, iOS Development, Cross-platform Apps", Branch = "Computer Science and Engineering", Credits = 3, Semester = 7, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 8
            new Subject { Id = Guid.NewGuid(), Name = "Big Data Analytics", Code = "CST405", Description = "Hadoop, MapReduce, Spark, NoSQL Databases, Data Mining", Branch = "Computer Science and Engineering", Credits = 3, Semester = 8, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Internet of Things", Code = "CST406", Description = "IoT Architecture, Sensors, Communication Protocols, IoT Applications", Branch = "Computer Science and Engineering", Credits = 3, Semester = 8, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Blockchain Technology", Code = "CST407", Description = "Distributed Ledger, Cryptocurrency, Smart Contracts, DApps", Branch = "Computer Science and Engineering", Credits = 3, Semester = 8, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
        };
    }

    private static List<Subject> GetECESubjects()
    {
        return new List<Subject>
        {
            // Semester 3
            new Subject { Id = Guid.NewGuid(), Name = "Analog Electronics", Code = "ECT201", Description = "Diodes, BJT, FET, Amplifiers, Feedback Circuits", Branch = "Electronics and Communication Engineering", Credits = 4, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Signals and Systems", Code = "ECT203", Description = "Signal Analysis, Fourier Series, Laplace Transform, Z-Transform", Branch = "Electronics and Communication Engineering", Credits = 4, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Network Theory", Code = "ECT205", Description = "Network Theorems, Two-Port Networks, Filters, Transmission Lines", Branch = "Electronics and Communication Engineering", Credits = 4, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Digital Electronics", Code = "ECT207", Description = "Logic Gates, Combinational Circuits, Sequential Circuits, VHDL", Branch = "Electronics and Communication Engineering", Credits = 4, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 4
            new Subject { Id = Guid.NewGuid(), Name = "Electromagnetic Fields", Code = "ECT202", Description = "Maxwell's Equations, Wave Propagation, Transmission Lines", Branch = "Electronics and Communication Engineering", Credits = 4, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Microprocessors and Microcontrollers", Code = "ECT204", Description = "8086, ARM Architecture, Assembly Programming, Interfacing", Branch = "Electronics and Communication Engineering", Credits = 4, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Linear Integrated Circuits", Code = "ECT206", Description = "Op-Amps, Timers, PLLs, Voltage Regulators, ADC/DAC", Branch = "Electronics and Communication Engineering", Credits = 4, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Control Systems", Code = "ECT208", Description = "Transfer Functions, Stability Analysis, PID Controllers", Branch = "Electronics and Communication Engineering", Credits = 4, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 5
            new Subject { Id = Guid.NewGuid(), Name = "Communication Systems", Code = "ECT301", Description = "Amplitude Modulation, Frequency Modulation, Digital Modulation", Branch = "Electronics and Communication Engineering", Credits = 4, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Digital Signal Processing", Code = "ECT303", Description = "DFT, FFT, FIR Filters, IIR Filters, DSP Processors", Branch = "Electronics and Communication Engineering", Credits = 4, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "VLSI Design", Code = "ECT305", Description = "CMOS Logic, VLSI Design Flow, FPGA, Hardware Description Languages", Branch = "Electronics and Communication Engineering", Credits = 3, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Antenna and Wave Propagation", Code = "ECT307", Description = "Antenna Fundamentals, Radiation Patterns, Microwave Antennas", Branch = "Electronics and Communication Engineering", Credits = 3, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 6
            new Subject { Id = Guid.NewGuid(), Name = "Computer Communication Networks", Code = "ECT302", Description = "Network Protocols, TCP/IP, Routing, Network Security", Branch = "Electronics and Communication Engineering", Credits = 4, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Optical Communication", Code = "ECT304", Description = "Fiber Optics, Optical Sources, Detectors, WDM Systems", Branch = "Electronics and Communication Engineering", Credits = 3, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Embedded Systems", Code = "ECT306", Description = "Real-Time Systems, RTOS, Embedded Linux, IoT", Branch = "Electronics and Communication Engineering", Credits = 3, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Information Theory and Coding", Code = "ECT308", Description = "Entropy, Channel Coding, Error Correction, Cryptography", Branch = "Electronics and Communication Engineering", Credits = 3, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 7
            new Subject { Id = Guid.NewGuid(), Name = "Wireless Communication", Code = "ECT401", Description = "Mobile Communication, Cellular Systems, 4G/5G Networks", Branch = "Electronics and Communication Engineering", Credits = 3, Semester = 7, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Digital Image Processing", Code = "ECT403", Description = "Image Enhancement, Segmentation, Pattern Recognition", Branch = "Electronics and Communication Engineering", Credits = 3, Semester = 7, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Microwave Engineering", Code = "ECT405", Description = "Microwave Components, Waveguides, Microwave Tubes", Branch = "Electronics and Communication Engineering", Credits = 3, Semester = 7, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
        };
    }

    private static List<Subject> GetMechanicalSubjects()
    {
        return new List<Subject>
        {
            // Semester 3
            new Subject { Id = Guid.NewGuid(), Name = "Engineering Mechanics", Code = "MET201", Description = "Statics, Dynamics, Kinematics, Kinetics", Branch = "Mechanical Engineering", Credits = 4, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Material Science", Code = "MET203", Description = "Crystal Structures, Phase Diagrams, Heat Treatment, Composites", Branch = "Mechanical Engineering", Credits = 3, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Thermodynamics", Code = "MET205", Description = "Laws of Thermodynamics, Entropy, Heat Engines, Refrigeration", Branch = "Mechanical Engineering", Credits = 4, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Manufacturing Processes", Code = "MET207", Description = "Casting, Welding, Machining, Metal Forming", Branch = "Mechanical Engineering", Credits = 3, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 4
            new Subject { Id = Guid.NewGuid(), Name = "Mechanics of Materials", Code = "MET202", Description = "Stress, Strain, Bending, Torsion, Deflection", Branch = "Mechanical Engineering", Credits = 4, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Fluid Mechanics", Code = "MET204", Description = "Fluid Statics, Dynamics, Bernoulli's Equation, Flow Measurements", Branch = "Mechanical Engineering", Credits = 4, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Applied Thermodynamics", Code = "MET206", Description = "Gas Power Cycles, Vapor Cycles, Air Compressors", Branch = "Mechanical Engineering", Credits = 3, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Machine Drawing", Code = "MET208", Description = "Assembly Drawings, Part Drawings, Fits and Tolerances", Branch = "Mechanical Engineering", Credits = 3, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 5
            new Subject { Id = Guid.NewGuid(), Name = "Design of Machine Elements", Code = "MET301", Description = "Shaft Design, Bearings, Gears, Springs, Clutches", Branch = "Mechanical Engineering", Credits = 4, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Heat and Mass Transfer", Code = "MET303", Description = "Conduction, Convection, Radiation, Heat Exchangers", Branch = "Mechanical Engineering", Credits = 4, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Metrology and Measurements", Code = "MET305", Description = "Linear Measurements, Angular Measurements, Quality Control", Branch = "Mechanical Engineering", Credits = 3, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Turbo Machines", Code = "MET307", Description = "Hydraulic Turbines, Centrifugal Pumps, Steam Turbines", Branch = "Mechanical Engineering", Credits = 3, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 6
            new Subject { Id = Guid.NewGuid(), Name = "Theory of Machines", Code = "MET302", Description = "Mechanisms, Kinematics, Dynamics of Machinery, Balancing", Branch = "Mechanical Engineering", Credits = 4, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Computer Aided Design", Code = "MET304", Description = "CAD Software, 3D Modeling, Finite Element Analysis", Branch = "Mechanical Engineering", Credits = 3, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Refrigeration and Air Conditioning", Code = "MET306", Description = "Refrigeration Cycles, Air Conditioning Systems, Load Calculations", Branch = "Mechanical Engineering", Credits = 3, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Industrial Engineering", Code = "MET308", Description = "Production Planning, Inventory Control, Quality Management", Branch = "Mechanical Engineering", Credits = 3, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 7
            new Subject { Id = Guid.NewGuid(), Name = "Automobile Engineering", Code = "MET401", Description = "I.C. Engines, Vehicle Chassis, Transmission Systems", Branch = "Mechanical Engineering", Credits = 3, Semester = 7, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Renewable Energy Systems", Code = "MET403", Description = "Solar Energy, Wind Energy, Biomass, Fuel Cells", Branch = "Mechanical Engineering", Credits = 3, Semester = 7, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Robotics and Automation", Code = "MET405", Description = "Robot Kinematics, Actuators, Sensors, Industrial Automation", Branch = "Mechanical Engineering", Credits = 3, Semester = 7, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
        };
    }

    private static List<Subject> GetCivilSubjects()
    {
        return new List<Subject>
        {
            // Semester 3
            new Subject { Id = Guid.NewGuid(), Name = "Mechanics of Solids", Code = "CET201", Description = "Stress, Strain, Beams, Torsion, Columns", Branch = "Civil Engineering", Credits = 4, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Fluid Mechanics", Code = "CET203", Description = "Fluid Properties, Hydrostatics, Flow Measurements", Branch = "Civil Engineering", Credits = 4, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Surveying", Code = "CET205", Description = "Leveling, Theodolite, Tacheometry, Total Station", Branch = "Civil Engineering", Credits = 3, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Building Materials and Construction", Code = "CET207", Description = "Cement, Aggregates, Concrete, Masonry, Construction Methods", Branch = "Civil Engineering", Credits = 3, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 4
            new Subject { Id = Guid.NewGuid(), Name = "Structural Analysis", Code = "CET202", Description = "Analysis of Determinate Structures, Influence Lines, Arches", Branch = "Civil Engineering", Credits = 4, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Geotechnical Engineering", Code = "CET204", Description = "Soil Mechanics, Soil Tests, Foundation Engineering", Branch = "Civil Engineering", Credits = 4, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Hydraulics", Code = "CET206", Description = "Open Channel Flow, Pipe Flow, Hydraulic Machines", Branch = "Civil Engineering", Credits = 4, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Engineering Geology", Code = "CET208", Description = "Minerals, Rocks, Geological Maps, Remote Sensing", Branch = "Civil Engineering", Credits = 3, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 5
            new Subject { Id = Guid.NewGuid(), Name = "Design of Reinforced Concrete Elements", Code = "CET301", Description = "RCC Beams, Slabs, Columns, Footings, Limit State Design", Branch = "Civil Engineering", Credits = 4, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Transportation Engineering", Code = "CET303", Description = "Highway Engineering, Traffic Engineering, Pavement Design", Branch = "Civil Engineering", Credits = 4, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Environmental Engineering", Code = "CET305", Description = "Water Supply, Wastewater Treatment, Air Pollution", Branch = "Civil Engineering", Credits = 3, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Geomatics Engineering", Code = "CET307", Description = "GPS, GIS, Photogrammetry, Remote Sensing Applications", Branch = "Civil Engineering", Credits = 3, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 6
            new Subject { Id = Guid.NewGuid(), Name = "Design of Steel Structures", Code = "CET302", Description = "Steel Beams, Columns, Connections, Trusses", Branch = "Civil Engineering", Credits = 4, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Water Resources Engineering", Code = "CET304", Description = "Hydrology, Irrigation, Dams, Reservoirs", Branch = "Civil Engineering", Credits = 4, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Quantity Surveying and Valuation", Code = "CET306", Description = "Estimation, Costing, Valuation, Contracts", Branch = "Civil Engineering", Credits = 3, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Construction Planning and Management", Code = "CET308", Description = "CPM, PERT, Project Management, Scheduling", Branch = "Civil Engineering", Credits = 3, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 7
            new Subject { Id = Guid.NewGuid(), Name = "Advanced Structural Analysis", Code = "CET401", Description = "Matrix Methods, Finite Element Method", Branch = "Civil Engineering", Credits = 3, Semester = 7, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Foundation Engineering", Code = "CET403", Description = "Shallow Foundations, Deep Foundations, Pile Foundations", Branch = "Civil Engineering", Credits = 3, Semester = 7, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Disaster Management", Code = "CET405", Description = "Earthquakes, Floods, Landslides, Risk Assessment", Branch = "Civil Engineering", Credits = 3, Semester = 7, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
        };
    }

    private static List<Subject> GetEEESubjects()
    {
        return new List<Subject>
        {
            // Semester 3
            new Subject { Id = Guid.NewGuid(), Name = "Electric Circuits", Code = "EET201", Description = "Network Theorems, AC Circuits, Resonance, Two-Port Networks", Branch = "Electrical and Electronics Engineering", Credits = 4, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Analog Electronics", Code = "EET203", Description = "Diodes, Transistors, Amplifiers, Oscillators", Branch = "Electrical and Electronics Engineering", Credits = 4, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Electrical Machines - I", Code = "EET205", Description = "DC Machines, Transformers, Equivalent Circuits", Branch = "Electrical and Electronics Engineering", Credits = 4, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Electromagnetic Theory", Code = "EET207", Description = "Maxwell's Equations, Wave Propagation, Transmission Lines", Branch = "Electrical and Electronics Engineering", Credits = 3, Semester = 3, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 4
            new Subject { Id = Guid.NewGuid(), Name = "Signals and Systems", Code = "EET202", Description = "Signal Analysis, Fourier Transform, Laplace Transform", Branch = "Electrical and Electronics Engineering", Credits = 4, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Digital Electronics", Code = "EET204", Description = "Logic Gates, Flip-Flops, Counters, Registers", Branch = "Electrical and Electronics Engineering", Credits = 4, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Electrical Machines - II", Code = "EET206", Description = "Induction Motors, Synchronous Machines, Special Machines", Branch = "Electrical and Electronics Engineering", Credits = 4, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Control Systems", Code = "EET208", Description = "Transfer Functions, Stability, PID Controllers, State Space", Branch = "Electrical and Electronics Engineering", Credits = 4, Semester = 4, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 5
            new Subject { Id = Guid.NewGuid(), Name = "Power Electronics", Code = "EET301", Description = "Rectifiers, Inverters, Choppers, AC-AC Converters", Branch = "Electrical and Electronics Engineering", Credits = 4, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Power System Analysis", Code = "EET303", Description = "Load Flow, Fault Analysis, Stability Studies", Branch = "Electrical and Electronics Engineering", Credits = 4, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Microprocessors and Microcontrollers", Code = "EET305", Description = "8086, ARM, Assembly Programming, Interfacing", Branch = "Electrical and Electronics Engineering", Credits = 3, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Measurements and Instrumentation", Code = "EET307", Description = "Measuring Instruments, Transducers, Data Acquisition", Branch = "Electrical and Electronics Engineering", Credits = 3, Semester = 5, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 6
            new Subject { Id = Guid.NewGuid(), Name = "Digital Signal Processing", Code = "EET302", Description = "DFT, FFT, Digital Filters, DSP Applications", Branch = "Electrical and Electronics Engineering", Credits = 3, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Electric Drives and Control", Code = "EET304", Description = "DC Drives, AC Drives, Speed Control Methods", Branch = "Electrical and Electronics Engineering", Credits = 4, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Power System Protection", Code = "EET306", Description = "Faults, Relays, Circuit Breakers, Protection Schemes", Branch = "Electrical and Electronics Engineering", Credits = 3, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Electrical Machine Design", Code = "EET308", Description = "Design of Transformers, DC Machines, Induction Motors", Branch = "Electrical and Electronics Engineering", Credits = 3, Semester = 6, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },

            // Semester 7
            new Subject { Id = Guid.NewGuid(), Name = "High Voltage Engineering", Code = "EET401", Description = "Insulation, Breakdown, Lightning, HVDC Transmission", Branch = "Electrical and Electronics Engineering", Credits = 3, Semester = 7, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Renewable Energy Systems", Code = "EET403", Description = "Solar, Wind, Biomass, Fuel Cells, Grid Integration", Branch = "Electrical and Electronics Engineering", Credits = 3, Semester = 7, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Subject { Id = Guid.NewGuid(), Name = "Smart Grid Technology", Code = "EET405", Description = "Smart Meters, Demand Response, Distributed Generation", Branch = "Electrical and Electronics Engineering", Credits = 3, Semester = 7, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
        };
    }
}
