using LearningPlatform.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace LearningPlatform.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Existing tables
        public DbSet<Course> Courses { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<Quiz> Quizzes { get; set; }
        public DbSet<Question> Questions { get; set; }

        // New table for authentication
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Course configuration
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(e => e.CourseId);
                entity.Property(e => e.CourseId).ValueGeneratedOnAdd();
            });

            // Module configuration  
            modelBuilder.Entity<Module>(entity =>
            {
                entity.HasKey(e => e.ModuleId);
                entity.Property(e => e.ModuleId).ValueGeneratedOnAdd();
            });

            // Quiz configuration
            modelBuilder.Entity<Quiz>(entity =>
            {
                entity.HasKey(e => e.QuizId);
                entity.Property(e => e.QuizId).ValueGeneratedOnAdd();
            });

            // Question configuration
            modelBuilder.Entity<Question>(entity =>
            {
                entity.HasKey(e => e.QuestionId);
                entity.Property(e => e.QuestionId).ValueGeneratedOnAdd();
            });

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.UserId).ValueGeneratedOnAdd();
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            // Existing relationships
            modelBuilder.Entity<Course>()
                .HasMany(c => c.Modules)
                .WithOne(m => m.Course)
                .HasForeignKey(m => m.CourseId);

            modelBuilder.Entity<Module>()
                .HasMany(m => m.Quizzes)
                .WithOne(q => q.Module)
                .HasForeignKey(q => q.ModuleId);

            modelBuilder.Entity<Quiz>()
                .HasMany(q => q.Questions)
                .WithOne(qu => qu.Quiz)
                .HasForeignKey(qu => qu.QuizId);
        }
    }

    public static class DataSeeder
    {
        public static void SeedData(ApplicationDbContext context)
        {
            // Only seed if there's no data
            if (context.Courses.Any())
                return;

            var courses = new List<Course>();

            // Course 1: Introduction to Programming
            courses.Add(CreateCourse(
                "Introduction to Programming",
                "Learn the basics of programming with this comprehensive course.",
                new[]
                {
                    ("Variables and Data Types", "Variables are containers for storing data values. Data types specify what kind of data can be stored. Common types include integers, floats, strings, and booleans."),
                    ("Control Structures", "Control structures like if-else statements and loops control the flow of program execution, enabling decision-making and repetition."),
                    ("Functions and Methods", "Functions are reusable blocks of code that perform specific tasks. They help organize code and make it more maintainable.")
                },
                new[]
                {
                    ("What is a variable?", "A container for data", "A type of loop", "A function", "A class", "A"),
                    ("Which is a data type?", "Integer", "Loop", "Function", "Method", "A"),
                    ("What does if-else do?", "Stores data", "Makes decisions", "Defines functions", "Creates loops", "B"),
                    ("What is a loop used for?", "Storing variables", "Repeating code", "Defining classes", "Creating functions", "B"),
                    ("What is a function?", "A variable", "A data type", "A reusable code block", "A loop", "C"),
                    ("Functions help with?", "Data storage", "Code organization", "Variable creation", "Loop execution", "B")
                }
            ));

            // Course 2: Web Development Fundamentals
            courses.Add(CreateCourse(
                "Web Development Fundamentals",
                "Master the essential technologies for building modern websites.",
                new[]
                {
                    ("HTML Basics", "HTML (HyperText Markup Language) is the standard markup language for creating web pages. It uses tags to structure content like headings, paragraphs, links, and images."),
                    ("CSS Styling", "CSS (Cascading Style Sheets) is used to style and layout web pages. It controls colors, fonts, spacing, and responsive design for different screen sizes."),
                    ("JavaScript Essentials", "JavaScript adds interactivity to web pages. It can respond to user events, manipulate the DOM, validate forms, and communicate with servers.")
                },
                new[]
                {
                    ("What does HTML stand for?", "HyperText Markup Language", "High Tech Modern Language", "Home Tool Markup Language", "Hyperlinks Text Markup", "A"),
                    ("HTML uses what to structure content?", "Classes", "Tags", "Styles", "Scripts", "B"),
                    ("CSS is used for?", "Programming logic", "Styling web pages", "Database queries", "Server configuration", "B"),
                    ("CSS controls which aspects?", "Server logic", "Colors and fonts", "Database structure", "File systems", "B"),
                    ("JavaScript adds what to pages?", "Structure", "Styling", "Interactivity", "Markup", "C"),
                    ("JavaScript can manipulate?", "CSS files", "The DOM", "HTML tags only", "Server databases", "B")
                }
            ));
            // Course 1: Introduction to Programming
            courses.Add(CreateCourse(
                "Introduction to Programming",
                "Learn the basics of programming with this comprehensive course.",
                new[]
                {
                    ("Variables and Data Types", "Variables are containers for storing data values. Data types specify what kind of data can be stored. Common types include integers, floats, strings, and booleans."),
                    ("Control Structures", "Control structures like if-else statements and loops control the flow of program execution, enabling decision-making and repetition."),
                    ("Functions and Methods", "Functions are reusable blocks of code that perform specific tasks. They help organize code and make it more maintainable.")
                },
                new[]
                {
                    ("What is a variable?", "A container for data", "A type of loop", "A function", "A class", "A"),
                    ("Which is a data type?", "Integer", "Loop", "Function", "Method", "A"),
                    ("What does if-else do?", "Stores data", "Makes decisions", "Defines functions", "Creates loops", "B"),
                    ("What is a loop used for?", "Storing variables", "Repeating code", "Defining classes", "Creating functions", "B"),
                    ("What is a function?", "A variable", "A data type", "A reusable code block", "A loop", "C"),
                    ("Functions help with?", "Data storage", "Code organization", "Variable creation", "Loop execution", "B")
                }
            ));

            // Course 2: Web Development Fundamentals
            courses.Add(CreateCourse(
                "Web Development Fundamentals",
                "Master the essential technologies for building modern websites.",
                new[]
                {
                    ("HTML Basics", "HTML (HyperText Markup Language) is the standard markup language for creating web pages. It uses tags to structure content like headings, paragraphs, links, and images."),
                    ("CSS Styling", "CSS (Cascading Style Sheets) is used to style and layout web pages. It controls colors, fonts, spacing, and responsive design for different screen sizes."),
                    ("JavaScript Essentials", "JavaScript adds interactivity to web pages. It can respond to user events, manipulate the DOM, validate forms, and communicate with servers.")
                },
                new[]
                {
                    ("What does HTML stand for?", "HyperText Markup Language", "High Tech Modern Language", "Home Tool Markup Language", "Hyperlinks Text Markup", "A"),
                    ("HTML uses what to structure content?", "Classes", "Tags", "Styles", "Scripts", "B"),
                    ("CSS is used for?", "Programming logic", "Styling web pages", "Database queries", "Server configuration", "B"),
                    ("CSS controls which aspects?", "Server logic", "Colors and fonts", "Database structure", "File systems", "B"),
                    ("JavaScript adds what to pages?", "Structure", "Styling", "Interactivity", "Markup", "C"),
                    ("JavaScript can manipulate?", "CSS files", "The DOM", "HTML tags only", "Server databases", "B")
                }
            ));

            // Course 3: Database Design
            courses.Add(CreateCourse(
                "Database Design",
                "Learn to design efficient and scalable database systems.",
                new[]
                {
                    ("Relational Database Concepts", "Relational databases organize data into tables with rows and columns. They use keys to establish relationships between tables and ensure data integrity."),
                    ("SQL Fundamentals", "SQL (Structured Query Language) is used to interact with databases. Key operations include SELECT for querying, INSERT for adding, UPDATE for modifying, and DELETE for removing data."),
                    ("Normalization and Optimization", "Database normalization reduces redundancy and improves data integrity. Optimization techniques like indexing improve query performance and overall database efficiency.")
                },
                new[]
                {
                    ("What are relational databases organized into?", "Files", "Tables", "Arrays", "Lists", "B"),
                    ("What establishes relationships?", "Columns", "Rows", "Keys", "Values", "C"),
                    ("SQL stands for?", "Standard Query Language", "Structured Query Language", "Simple Query Language", "System Query Language", "B"),
                    ("Which SQL command queries data?", "INSERT", "DELETE", "SELECT", "UPDATE", "C"),
                    ("Normalization reduces?", "Performance", "Redundancy", "Speed", "Storage", "B"),
                    ("What improves query performance?", "Redundancy", "Indexing", "Duplication", "Complexity", "B")
                }
            ));

            // Course 4: Python Programming
            courses.Add(CreateCourse(
                "Python Programming",
                "Master Python from basics to advanced concepts.",
                new[]
                {
                    ("Python Syntax and Basics", "Python is known for its clean, readable syntax. It uses indentation for code blocks and has dynamic typing, making it beginner-friendly yet powerful."),
                    ("Data Structures in Python", "Python provides built-in data structures like lists, tuples, dictionaries, and sets. Each has specific use cases and performance characteristics."),
                    ("Object-Oriented Python", "Python supports object-oriented programming with classes and objects. This paradigm helps organize complex code through encapsulation, inheritance, and polymorphism.")
                },
                new[]
                {
                    ("Python is known for?", "Complex syntax", "Readable syntax", "No syntax", "Hidden syntax", "B"),
                    ("Python uses what for code blocks?", "Braces", "Indentation", "Semicolons", "Parentheses", "B"),
                    ("Which is a Python data structure?", "Array", "Dictionary", "Pointer", "Reference", "B"),
                    ("Lists in Python are?", "Immutable", "Mutable", "Static", "Compiled", "B"),
                    ("OOP stands for?", "Object-Oriented Programming", "Open Operation Protocol", "Organized Object Process", "Output Operation Program", "A"),
                    ("Classes help with?", "Randomness", "Code organization", "File deletion", "Network speed", "B")
                }
            ));

            // Course 5: Data Science Basics
            courses.Add(CreateCourse(
                "Data Science Basics",
                "Introduction to data analysis and visualization.",
                new[]
                {
                    ("Data Analysis Fundamentals", "Data analysis involves collecting, cleaning, and transforming data to extract meaningful insights. It uses statistical methods and computational tools."),
                    ("Data Visualization", "Visualization transforms data into charts, graphs, and dashboards. Effective visualizations communicate patterns, trends, and outliers clearly."),
                    ("Statistical Methods", "Statistics provides tools for understanding data distributions, testing hypotheses, and making predictions. Key concepts include mean, median, variance, and correlation.")
                },
                new[]
                {
                    ("Data analysis involves?", "Only collection", "Cleaning and transforming", "Just visualization", "Only storage", "B"),
                    ("What tools are used?", "Only calculators", "Statistical methods", "Just spreadsheets", "Only databases", "B"),
                    ("Visualization transforms data into?", "Text files", "Charts and graphs", "Code", "Databases", "B"),
                    ("Good visualizations show?", "Random data", "Patterns and trends", "Source code", "Raw numbers", "B"),
                    ("Statistics helps with?", "Coding", "Understanding data", "Web design", "File management", "B"),
                    ("Mean is a measure of?", "Spread", "Central tendency", "Correlation", "Variance", "B")
                }
            ));

            // Course 6: Machine Learning Introduction
            courses.Add(CreateCourse(
                "Machine Learning Introduction",
                "Explore the fundamentals of machine learning and AI.",
                new[]
                {
                    ("Supervised Learning", "Supervised learning trains models on labeled data. The algorithm learns patterns from input-output pairs to make predictions on new, unseen data."),
                    ("Unsupervised Learning", "Unsupervised learning finds patterns in unlabeled data. Common techniques include clustering, which groups similar items, and dimensionality reduction."),
                    ("Model Evaluation", "Evaluating models involves metrics like accuracy, precision, and recall. Cross-validation helps ensure models generalize well to new data.")
                },
                new[]
                {
                    ("Supervised learning uses?", "Unlabeled data", "Labeled data", "No data", "Random data", "B"),
                    ("It learns from?", "Guessing", "Input-output pairs", "Random values", "File names", "B"),
                    ("Unsupervised learning finds?", "Labels", "Patterns", "Errors", "Code", "B"),
                    ("Clustering does what?", "Labels data", "Groups similar items", "Deletes data", "Compiles code", "B"),
                    ("Accuracy is a?", "Data type", "Evaluation metric", "Algorithm", "Database", "B"),
                    ("Cross-validation ensures?", "Speed", "Generalization", "Complexity", "Size", "B")
                }
            ));

            // Course 7: Mobile App Development
            courses.Add(CreateCourse(
                "Mobile App Development",
                "Build native mobile applications for iOS and Android.",
                new[]
                {
                    ("Mobile UI/UX Design", "Mobile interfaces must be touch-friendly, responsive, and intuitive. Design considerations include screen size, gestures, and platform-specific guidelines."),
                    ("Native vs Cross-Platform", "Native development uses platform-specific languages (Swift/Kotlin) for best performance. Cross-platform frameworks (React Native, Flutter) allow code sharing."),
                    ("Mobile App Architecture", "Modern mobile apps use architectural patterns like MVVM or Clean Architecture. They handle data persistence, networking, and background tasks efficiently.")
                },
                new[]
                {
                    ("Mobile UIs must be?", "Complex", "Touch-friendly", "Text-only", "Static", "B"),
                    ("Design considers?", "Only color", "Screen size and gestures", "Just fonts", "Only icons", "B"),
                    ("Native development uses?", "Generic code", "Platform-specific languages", "Web languages", "Assembly", "B"),
                    ("Cross-platform allows?", "Only iOS", "Code sharing", "No development", "Web only", "B"),
                    ("MVVM is a?", "Database", "Architectural pattern", "Programming language", "File format", "B"),
                    ("Mobile apps handle?", "Only UI", "Networking and persistence", "Just colors", "Only buttons", "B")
                }
            ));

            // Course 8: Cloud Computing
            courses.Add(CreateCourse(
                "Cloud Computing",
                "Understand cloud infrastructure and services.",
                new[]
                {
                    ("Cloud Service Models", "Cloud computing offers IaaS (Infrastructure), PaaS (Platform), and SaaS (Software) as services. Each model provides different levels of abstraction and control."),
                    ("Cloud Deployment", "Deployment strategies include public, private, and hybrid clouds. Containerization and orchestration tools like Docker and Kubernetes streamline deployment."),
                    ("Cloud Security", "Cloud security involves identity management, encryption, network security, and compliance. Shared responsibility models define provider and customer security duties.")
                },
                new[]
                {
                    ("IaaS provides?", "Software only", "Infrastructure", "Nothing", "Games", "B"),
                    ("SaaS stands for?", "System as a Service", "Software as a Service", "Storage as a Service", "Server as a Service", "B"),
                    ("Public cloud is?", "Only private", "Shared infrastructure", "Local only", "No internet", "B"),
                    ("Docker is used for?", "Databases", "Containerization", "Web design", "File storage", "B"),
                    ("Cloud security includes?", "Only passwords", "Identity and encryption", "Just backups", "Only firewalls", "B"),
                    ("Shared responsibility means?", "Only provider secures", "Both provider and customer", "Only customer secures", "No security", "B")
                }
            ));

            // Course 9: Cybersecurity Fundamentals
            courses.Add(CreateCourse(
                "Cybersecurity Fundamentals",
                "Learn to protect systems and data from cyber threats.",
                new[]
                {
                    ("Security Principles", "Core security principles include confidentiality (protecting data), integrity (preventing unauthorized changes), and availability (ensuring system access)."),
                    ("Common Threats", "Cyber threats include malware, phishing, ransomware, and DDoS attacks. Understanding these threats is essential for implementing effective defenses."),
                    ("Security Best Practices", "Best practices include strong passwords, multi-factor authentication, regular updates, encryption, and security awareness training for users.")
                },
                new[]
                {
                    ("Confidentiality protects?", "Speed", "Data privacy", "Storage", "Memory", "B"),
                    ("Integrity prevents?", "Access", "Unauthorized changes", "Reading", "Backups", "B"),
                    ("Phishing is a type of?", "Software", "Social engineering attack", "Database", "Network protocol", "B"),
                    ("Ransomware does what?", "Speeds up systems", "Encrypts data for ransom", "Improves security", "Updates software", "B"),
                    ("MFA stands for?", "Multiple File Access", "Multi-Factor Authentication", "Main Frame Application", "Modern Fast Algorithm", "B"),
                    ("Strong passwords should be?", "Simple", "Complex and unique", "Shared", "Common words", "B")
                }
            ));

            // Course 10: DevOps Practices
            courses.Add(CreateCourse(
                "DevOps Practices",
                "Master continuous integration and deployment workflows.",
                new[]
                {
                    ("CI/CD Pipelines", "Continuous Integration automatically builds and tests code changes. Continuous Deployment automates releasing validated changes to production environments."),
                    ("Infrastructure as Code", "IaC treats infrastructure configuration as code, using tools like Terraform and Ansible. This enables version control and reproducible environments."),
                    ("Monitoring and Logging", "Effective monitoring tracks system health, performance metrics, and user behavior. Centralized logging helps diagnose issues and maintain system reliability.")
                },
                new[]
                {
                    ("CI stands for?", "Code Integration", "Continuous Integration", "Central Information", "Computer Interface", "B"),
                    ("CD automates?", "Coding", "Deployment", "Design", "Documentation", "B"),
                    ("IaC treats infrastructure as?", "Hardware", "Code", "Servers", "Networks", "B"),
                    ("Terraform is used for?", "Web design", "Infrastructure management", "Database queries", "Image editing", "B"),
                    ("Monitoring tracks?", "Only errors", "System health and metrics", "Just code", "Only users", "B"),
                    ("Logging helps with?", "Coding", "Diagnosing issues", "Design", "Marketing", "B")
                }
            ));

            // Course 11: Blockchain Technology
            courses.Add(CreateCourse(
                "Blockchain Technology",
                "Explore distributed ledger technology and cryptocurrencies.",
                new[]
                {
                    ("Blockchain Fundamentals", "Blockchain is a distributed ledger where transactions are recorded in blocks linked cryptographically. It provides transparency, immutability, and decentralization."),
                    ("Smart Contracts", "Smart contracts are self-executing programs on blockchain platforms like Ethereum. They automatically enforce agreements when predefined conditions are met."),
                    ("Cryptocurrency Basics", "Cryptocurrencies use blockchain for secure, decentralized digital transactions. Bitcoin pioneered the technology, with many alternatives following.")
                },
                new[]
                {
                    ("Blockchain is a?", "Database", "Distributed ledger", "File system", "Web server", "B"),
                    ("Blocks are linked how?", "Randomly", "Cryptographically", "Manually", "Sequentially only", "B"),
                    ("Smart contracts are?", "Paper documents", "Self-executing programs", "Manual agreements", "Court documents", "B"),
                    ("Ethereum supports?", "Only Bitcoin", "Smart contracts", "No programming", "Just mining", "B"),
                    ("Bitcoin was the first?", "Social network", "Cryptocurrency", "Database", "Operating system", "B"),
                    ("Blockchain provides?", "Centralization", "Decentralization", "Single control", "No security", "B")
                }
            ));

            // Course 12: UI/UX Design
            courses.Add(CreateCourse(
                "UI/UX Design",
                "Create beautiful and user-friendly interfaces.",
                new[]
                {
                    ("Design Principles", "Good design follows principles like consistency, hierarchy, contrast, and balance. These principles guide users and create intuitive experiences."),
                    ("User Research", "Understanding users through research, personas, and user journeys ensures designs meet real needs. Testing with users validates design decisions."),
                    ("Prototyping and Testing", "Prototypes range from low-fidelity sketches to high-fidelity interactive mockups. Usability testing identifies issues before development begins.")
                },
                new[]
                {
                    ("Good design uses?", "Random colors", "Consistent principles", "Complex layouts", "Hidden elements", "B"),
                    ("Hierarchy helps with?", "Confusion", "User guidance", "Clutter", "Complexity", "B"),
                    ("User research creates?", "Code", "Personas and journeys", "Databases", "Servers", "B"),
                    ("Testing validates?", "Code quality", "Design decisions", "Server speed", "Database structure", "B"),
                    ("Prototypes can be?", "Only code", "Low or high fidelity", "Only text", "Only images", "B"),
                    ("Usability testing identifies?", "Profits", "Issues before development", "Marketing strategies", "Sales figures", "B")
                }
            ));

            // Course 13: Project Management
            courses.Add(CreateCourse(
                "Project Management",
                "Lead successful projects from start to finish.",
                new[]
                {
                    ("Agile Methodology", "Agile emphasizes iterative development, customer collaboration, and responding to change. Scrum and Kanban are popular Agile frameworks."),
                    ("Project Planning", "Effective planning involves defining scope, setting milestones, allocating resources, and identifying risks. Clear communication keeps stakeholders aligned."),
                    ("Team Leadership", "Good leaders motivate teams, resolve conflicts, and remove blockers. They foster collaboration and create environments where teams thrive.")
                },
                new[]
                {
                    ("Agile emphasizes?", "Fixed plans", "Iterative development", "No planning", "Solo work", "B"),
                    ("Scrum is a?", "Programming language", "Agile framework", "Database", "File format", "B"),
                    ("Project planning defines?", "Only budget", "Scope and milestones", "Just timeline", "Only tools", "B"),
                    ("Clear communication keeps?", "Secrets", "Stakeholders aligned", "Information hidden", "Teams separate", "B"),
                    ("Good leaders do what?", "Micromanage", "Motivate and support", "Avoid decisions", "Work alone", "B"),
                    ("Leaders should foster?", "Competition", "Collaboration", "Isolation", "Confusion", "B")
                }
            ));

            // Course 14: Digital Marketing
            courses.Add(CreateCourse(
                "Digital Marketing",
                "Master online marketing strategies and tools.",
                new[]
                {
                    ("SEO Fundamentals", "Search Engine Optimization improves website visibility in search results. Key factors include keywords, content quality, backlinks, and technical optimization."),
                    ("Social Media Marketing", "Social platforms offer targeted advertising and organic reach. Content strategy, engagement, and analytics drive successful social campaigns."),
                    ("Email Marketing", "Email remains effective for customer relationships and conversions. Segmentation, personalization, and automation improve campaign performance.")
                },
                new[]
                {
                    ("SEO improves?", "Code quality", "Search visibility", "Database speed", "Server uptime", "B"),
                    ("SEO factors include?", "Only images", "Keywords and content", "Just colors", "Only fonts", "B"),
                    ("Social media offers?", "Only text", "Targeted advertising", "No analytics", "Just images", "B"),
                    ("Content strategy drives?", "Confusion", "Successful campaigns", "Errors", "Delays", "B"),
                    ("Email marketing helps with?", "Coding", "Customer relationships", "Database design", "Server configuration", "B"),
                    ("Personalization improves?", "Complexity", "Campaign performance", "Loading time", "File size", "B")
                }
            ));

            // Course 15: Game Development
            courses.Add(CreateCourse(
                "Game Development",
                "Create engaging games from concept to release.",
                new[]
                {
                    ("Game Design Basics", "Game design involves mechanics, dynamics, and aesthetics. Balance, progression, and feedback loops keep players engaged and motivated."),
                    ("Game Engines", "Engines like Unity and Unreal provide tools for graphics, physics, and scripting. They accelerate development with built-in functionality."),
                    ("Game Programming", "Game code handles input, physics, AI, and rendering. Optimization ensures smooth performance across different platforms and devices.")
                },
                new[]
                {
                    ("Game design involves?", "Only graphics", "Mechanics and dynamics", "Just sound", "Only story", "B"),
                    ("Feedback loops keep players?", "Confused", "Engaged", "Frustrated", "Bored", "B"),
                    ("Unity is a?", "Programming language", "Game engine", "Database", "File format", "B"),
                    ("Game engines provide?", "Only textures", "Graphics and physics tools", "Just sounds", "Only scripts", "B"),
                    ("Game code handles?", "Only graphics", "Input and physics", "Just menus", "Only audio", "B"),
                    ("Optimization ensures?", "Larger files", "Smooth performance", "More bugs", "Slower speed", "B")
                }
            ));

            // Course 16: Artificial Intelligence
            courses.Add(CreateCourse(
                "Artificial Intelligence",
                "Deep dive into AI algorithms and applications.",
                new[]
                {
                    ("AI Fundamentals", "AI enables machines to perform tasks requiring human intelligence. It encompasses machine learning, natural language processing, computer vision, and robotics."),
                    ("Neural Networks", "Neural networks mimic brain structure with interconnected nodes. Deep learning uses multiple layers to learn complex patterns from large datasets."),
                    ("AI Ethics", "AI ethics addresses bias, privacy, accountability, and societal impact. Responsible AI development considers fairness, transparency, and human values.")
                },
                new[]
                {
                    ("AI enables machines to?", "Break down", "Perform intelligent tasks", "Consume power", "Make noise", "B"),
                    ("AI encompasses?", "Only gaming", "ML and NLP", "Just databases", "Only networking", "B"),
                    ("Neural networks mimic?", "Computers", "Brain structure", "Databases", "File systems", "B"),
                    ("Deep learning uses?", "Single layer", "Multiple layers", "No layers", "Random layers", "B"),
                    ("AI ethics addresses?", "Speed", "Bias and privacy", "Cost", "Complexity", "B"),
                    ("Responsible AI considers?", "Only profit", "Fairness and transparency", "Just speed", "Only size", "B")
                }
            ));

            // Course 17: Internet of Things
            courses.Add(CreateCourse(
                "Internet of Things",
                "Connect and control physical devices with IoT.",
                new[]
                {
                    ("IoT Architecture", "IoT systems include sensors, connectivity, data processing, and user interfaces. Edge computing reduces latency by processing data near devices."),
                    ("IoT Protocols", "MQTT, CoAP, and HTTP enable device communication. These protocols balance bandwidth, power consumption, and reliability requirements."),
                    ("IoT Security", "IoT security challenges include device authentication, data encryption, and network protection. Secure boot and updates prevent unauthorized access.")
                },
                new[]
                {
                    ("IoT systems include?", "Only sensors", "Sensors and connectivity", "Just software", "Only cloud", "B"),
                    ("Edge computing reduces?", "Functionality", "Latency", "Security", "Reliability", "B"),
                    ("MQTT is an?", "Operating system", "IoT protocol", "Programming language", "Database", "B"),
                    ("Protocols balance?", "Only speed", "Bandwidth and power", "Just cost", "Only size", "B"),
                    ("IoT security includes?", "Only passwords", "Authentication and encryption", "Just backups", "Only monitoring", "B"),
                    ("Secure boot prevents?", "Updates", "Unauthorized access", "Data storage", "Device operation", "B")
                }
            ));

            // Course 18: Data Engineering
            courses.Add(CreateCourse(
                "Data Engineering",
                "Build robust data pipelines and warehouses.",
                new[]
                {
                    ("Data Pipelines", "Pipelines extract, transform, and load data (ETL) from sources to destinations. They ensure data quality, consistency, and timely availability."),
                    ("Data Warehousing", "Data warehouses centralize data for analytics. They use dimensional modeling, star schemas, and optimization techniques for query performance."),
                    ("Big Data Technologies", "Technologies like Hadoop, Spark, and Kafka handle massive datasets. Distributed processing enables scalable data analysis and real-time streaming.")
                },
                new[]
                {
                    ("ETL stands for?", "Extract Transform Load", "Execute Test Launch", "Evaluate Transfer Link", "Enable Transfer Load", "A"),
                    ("Pipelines ensure?", "Complexity", "Data quality", "Slowness", "Errors", "B"),
                    ("Data warehouses centralize data for?", "Storage only", "Analytics", "Deletion", "Encryption", "B"),
                    ("Star schemas are used in?", "Web design", "Data warehousing", "Game development", "Mobile apps", "B"),
                    ("Hadoop handles?", "Small files", "Massive datasets", "Only text", "Just images", "B"),
                    ("Distributed processing enables?", "Single machine", "Scalable analysis", "Slower speed", "Data loss", "B")
                }
            ));

            // Course 19: Computer Networks
            courses.Add(CreateCourse(
                "Computer Networks",
                "Understand network protocols and infrastructure.",
                new[]
                {
                    ("Network Fundamentals", "Networks connect devices using protocols like TCP/IP. The OSI model's seven layers define how data travels from applications to physical media."),
                    ("Network Security", "Firewalls, VPNs, and intrusion detection systems protect networks. Encryption secures data in transit, while access controls limit unauthorized entry."),
                    ("Network Management", "Management involves monitoring performance, diagnosing issues, and optimizing throughput. Tools like SNMP and NetFlow provide visibility into network operations.")
                },
                new[]
                {
                    ("TCP/IP is a?", "Database", "Protocol suite", "Programming language", "File format", "B"),
                    ("OSI model has how many layers?", "Five", "Seven", "Three", "Ten", "B"),
                    ("Firewalls do what?", "Store data", "Protect networks", "Create websites", "Write code", "B"),
                    ("VPN stands for?", "Very Private Network", "Virtual Private Network", "Visual Protocol Network", "Variable Public Network", "B"),
                    ("SNMP is used for?", "Web browsing", "Network monitoring", "Email", "File transfer", "B"),
                    ("Network management involves?", "Only installation", "Monitoring and optimization", "Just documentation", "Only purchasing", "B")
                }
            ));

            // Course 20: Operating Systems
            courses.Add(CreateCourse(
                "Operating Systems",
                "Explore how operating systems manage resources.",
                new[]
                {
                    ("OS Architecture", "Operating systems manage hardware resources and provide services to applications. The kernel handles processes, memory, file systems, and device drivers."),
                    ("Process Management", "The OS schedules processes, manages threads, and handles inter-process communication. Context switching allows multitasking on single processors."),
                    ("Memory Management", "Memory management includes virtual memory, paging, and segmentation. These techniques optimize RAM usage and protect process address spaces.")
                },
                new[]
                {
                    ("OS manages?", "Only files", "Hardware resources", "Just programs", "Only networks", "B"),
                    ("Kernel handles?", "Only graphics", "Processes and memory", "Just audio", "Only input", "B"),
                    ("Process scheduling allows?", "Single task", "Multitasking", "No tasks", "Manual tasks", "B"),
                    ("Context switching enables?", "Data loss", "Running multiple processes", "System crashes", "Slower performance", "B"),
                    ("Virtual memory uses?", "Only RAM", "Disk space", "Only cache", "Only registers", "B"),
                    ("Paging optimizes?", "Disk only", "RAM usage", "Network only", "Graphics only", "B")
                }
            ));

            // Course 21: Software Testing
            courses.Add(CreateCourse(
                "Software Testing",
                "Ensure software quality through comprehensive testing.",
                new[]
                {
                    ("Testing Fundamentals", "Testing verifies software meets requirements and finds defects. Types include unit, integration, system, and acceptance testing at different levels."),
                    ("Test Automation", "Automated tests run repeatedly without manual intervention. Frameworks like Selenium, JUnit, and pytest increase efficiency and test coverage."),
                    ("Quality Assurance", "QA encompasses testing, code reviews, and process improvements. Continuous testing in CI/CD pipelines catches issues early in development.")
                },
                new[]
                {
                    ("Testing verifies?", "Nothing", "Requirements are met", "Speed only", "Size only", "B"),
                    ("Unit testing tests?", "Entire system", "Individual components", "Nothing", "Hardware", "B"),
                    ("Automated tests run?", "Once only", "Repeatedly", "Never", "Manually", "B"),
                    ("Selenium is used for?", "Database testing", "Web testing", "Network testing", "Audio testing", "B"),
                    ("QA encompasses?", "Only testing", "Testing and reviews", "Just documentation", "Only meetings", "B"),
                    ("Continuous testing catches issues?", "At the end", "Early in development", "Never", "After release", "B")
                }
            ));

            // Course 22: Algorithms and Data Structures
            courses.Add(CreateCourse(
                "Algorithms and Data Structures",
                "Master fundamental algorithms and data organization.",
                new[]
                {
                    ("Algorithm Analysis", "Algorithm efficiency is measured by time and space complexity using Big O notation. Understanding complexity helps choose appropriate solutions."),
                    ("Common Data Structures", "Arrays, linked lists, stacks, queues, trees, and graphs each have specific use cases. Choosing the right structure impacts performance significantly."),
                    ("Sorting and Searching", "Sorting algorithms like quicksort and mergesort organize data efficiently. Binary search rapidly finds elements in sorted datasets.")
                },
                new[]
                {
                    ("Big O notation measures?", "Size only", "Time and space complexity", "Color only", "Weight only", "B"),
                    ("Understanding complexity helps?", "Confuse developers", "Choose solutions", "Slow programs", "Break code", "B"),
                    ("Arrays provide?", "Random access", "Sequential only", "No access", "Write only", "A"),
                    ("Trees are useful for?", "Linear data", "Hierarchical data", "No data", "Random data", "B"),
                    ("Quicksort is a?", "Data structure", "Sorting algorithm", "Database", "Protocol", "B"),
                    ("Binary search requires?", "Unsorted data", "Sorted data", "Random data", "No data", "B")
                }
            ));

            // Course 23: API Development
            courses.Add(CreateCourse(
                "API Development",
                "Design and build robust RESTful APIs.",
                new[]
                {
                    ("REST Principles", "REST uses HTTP methods (GET, POST, PUT, DELETE) for CRUD operations. Resources are identified by URLs, and responses use standard status codes."),
                    ("API Design Best Practices", "Good APIs are consistent, versioned, and well-documented. They handle errors gracefully, use proper authentication, and support pagination."),
                    ("API Security", "Secure APIs use authentication (OAuth, JWT), rate limiting, and input validation. HTTPS encrypts data, and CORS controls cross-origin access.")
                },
                new[]
                {
                    ("REST uses which protocol?", "FTP", "HTTP", "SMTP", "SSH", "B"),
                    ("GET method is for?", "Creating", "Reading", "Updating", "Deleting", "B"),
                    ("Resources are identified by?", "Numbers only", "URLs", "Colors", "Sizes", "B"),
                    ("Good APIs should be?", "Inconsistent", "Well-documented", "Hidden", "Complex", "B"),
                    ("JWT is used for?", "Styling", "Authentication", "Layout", "Animation", "B"),
                    ("HTTPS provides?", "Speed", "Encryption", "Color", "Size", "B")
                }
            ));

            // Course 24: Version Control with Git
            courses.Add(CreateCourse(
                "Version Control with Git",
                "Master Git for effective code collaboration.",
                new[]
                {
                    ("Git Basics", "Git tracks code changes in repositories. Commands like commit, push, and pull manage local and remote code. Branches enable parallel development."),
                    ("Branching Strategies", "Git Flow and GitHub Flow organize development. Feature branches isolate work, while main/master branches contain production-ready code."),
                    ("Collaboration Workflows", "Pull requests enable code review before merging. Merge conflicts require manual resolution when changes overlap in the same files.")
                },
                new[]
                {
                    ("Git tracks?", "Only files", "Code changes", "Time only", "Users only", "B"),
                    ("Commit does what?", "Deletes code", "Saves changes", "Breaks code", "Compiles code", "B"),
                    ("Branches enable?", "Single development", "Parallel development", "No development", "Slow development", "B"),
                    ("Feature branches are for?", "Production", "Isolating work", "Deleting code", "Breaking builds", "B"),
                    ("Pull requests enable?", "Automatic merging", "Code review", "Code deletion", "System crashes", "B"),
                    ("Merge conflicts occur when?", "No changes", "Changes overlap", "Code is perfect", "Nothing happens", "B")
                }
            ));

            // Course 25: React Development
            courses.Add(CreateCourse(
                "React Development",
                "Build modern web applications with React.",
                new[]
                {
                    ("React Components", "React apps are built from components - reusable UI pieces. Components can be functional or class-based and manage their own state."),
                    ("State and Props", "Props pass data from parent to child components. State stores component data that changes over time, triggering re-renders on updates."),
                    ("React Hooks", "Hooks like useState and useEffect add state and lifecycle features to functional components. They simplify code and improve reusability.")
                },
                new[]
                {
                    ("React apps are built from?", "Pages only", "Components", "Files only", "Folders only", "B"),
                    ("Components are?", "Single-use", "Reusable", "Permanent", "Immovable", "B"),
                    ("Props do what?", "Delete data", "Pass data", "Break code", "Slow rendering", "B"),
                    ("State stores data that?", "Never changes", "Changes over time", "Is deleted", "Is hidden", "B"),
                    ("useState is a?", "Component", "Hook", "Protocol", "Database", "B"),
                    ("Hooks simplify?", "Complexity", "Code", "Errors", "Bugs", "B")
                }
            ));

            // Course 26: Node.js Backend
            courses.Add(CreateCourse(
                "Node.js Backend",
                "Create scalable server-side applications with Node.js.",
                new[]
                {
                    ("Node.js Fundamentals", "Node.js runs JavaScript on the server using the V8 engine. Its event-driven, non-blocking architecture handles concurrent requests efficiently."),
                    ("Express Framework", "Express simplifies building web servers with routing, middleware, and request handling. It's minimal yet powerful for REST APIs and web apps."),
                    ("Asynchronous Programming", "Async/await syntax handles asynchronous operations cleanly. Promises manage async code flow, avoiding callback hell and improving readability.")
                },
                new[]
                {
                    ("Node.js runs JavaScript where?", "Browser only", "Server", "Database", "Mobile only", "B"),
                    ("Node.js architecture is?", "Blocking", "Non-blocking", "Synchronous only", "Single-threaded only", "B"),
                    ("Express is a?", "Database", "Framework", "Language", "Protocol", "B"),
                    ("Express simplifies?", "Confusion", "Building servers", "Breaking code", "Deleting files", "B"),
                    ("Async/await handles?", "Only errors", "Asynchronous operations", "Only loops", "Only variables", "B"),
                    ("Promises help avoid?", "Speed", "Callback hell", "Security", "Testing", "B")
                }
            ));

            // Course 27: Docker Containers
            courses.Add(CreateCourse(
                "Docker Containers",
                "Package and deploy applications with Docker.",
                new[]
                {
                    ("Container Basics", "Containers package applications with dependencies for consistent deployment. Unlike VMs, containers share the host OS kernel, making them lightweight."),
                    ("Docker Images", "Images are read-only templates for containers. Dockerfiles define image contents with instructions for installing software and copying files."),
                    ("Container Orchestration", "Docker Compose manages multi-container apps locally. Kubernetes orchestrates containers at scale across clusters with auto-scaling and self-healing.")
                },
                new[]
                {
                    ("Containers package apps with?", "Nothing", "Dependencies", "Only code", "Only data", "B"),
                    ("Containers are more lightweight than?", "Processes", "VMs", "Threads", "Functions", "B"),
                    ("Docker images are?", "Writable", "Read-only templates", "Databases", "Networks", "B"),
                    ("Dockerfiles define?", "Databases", "Image contents", "Networks", "Users", "B"),
                    ("Docker Compose manages?", "Single containers", "Multi-container apps", "Nothing", "Only images", "B"),
                    ("Kubernetes provides?", "Manual scaling", "Auto-scaling", "No scaling", "Random scaling", "B")
                }
            ));

            // Course 28: Angular Framework
            courses.Add(CreateCourse(
                "Angular Framework",
                "Build enterprise applications with Angular.",
                new[]
                {
                    ("Angular Architecture", "Angular uses TypeScript and component-based architecture. It includes dependency injection, routing, and form handling out of the box."),
                    ("Angular Components", "Components consist of TypeScript classes, HTML templates, and CSS styles. They communicate through @Input and @Output decorators."),
                    ("Angular Services", "Services provide shared logic across components. Dependency injection makes services available throughout the application efficiently.")
                },
                new[]
                {
                    ("Angular uses which language?", "JavaScript only", "TypeScript", "Python", "Java", "B"),
                    ("Angular includes what built-in?", "Nothing", "Routing and DI", "Only styling", "Only HTML", "B"),
                    ("Components consist of?", "Only HTML", "Classes, templates, and styles", "Just JavaScript", "Only CSS", "B"),
                    ("@Input decorator is for?", "Output", "Receiving data", "Styling", "Routing", "B"),
                    ("Services provide?", "Random data", "Shared logic", "Only errors", "Only logs", "B"),
                    ("Dependency injection makes services?", "Unavailable", "Available throughout app", "Hidden", "Deleted", "B")
                }
            ));

            // Course 29: GraphQL
            courses.Add(CreateCourse(
                "GraphQL",
                "Query APIs efficiently with GraphQL.",
                new[]
                {
                    ("GraphQL Basics", "GraphQL is a query language for APIs. Clients request exactly the data they need, reducing over-fetching and under-fetching problems."),
                    ("Schema and Types", "GraphQL schemas define available data and operations. Types specify data structures, while queries, mutations, and subscriptions define operations."),
                    ("Resolvers", "Resolvers fetch data for each field in a query. They connect GraphQL schema to data sources like databases, REST APIs, or other services.")
                },
                new[]
                {
                    ("GraphQL is a?", "Database", "Query language", "Programming language", "Framework", "B"),
                    ("Clients request?", "Everything", "Exactly what they need", "Nothing", "Random data", "B"),
                    ("Schemas define?", "Colors", "Available data", "Networks", "Servers", "B"),
                    ("Mutations are for?", "Reading only", "Modifying data", "Deleting schemas", "Breaking queries", "B"),
                    ("Resolvers do what?", "Style pages", "Fetch data", "Delete files", "Break code", "B"),
                    ("Resolvers connect schema to?", "Nothing", "Data sources", "Styles", "Colors", "B")
                }
            ));

            // Course 30: MongoDB
            courses.Add(CreateCourse(
                "MongoDB",
                "Work with NoSQL databases using MongoDB.",
                new[]
                {
                    ("NoSQL Concepts", "MongoDB stores data in flexible JSON-like documents. Unlike relational databases, it doesn't require predefined schemas, allowing rapid iteration."),
                    ("CRUD Operations", "MongoDB provides methods for creating, reading, updating, and deleting documents. The aggregation framework enables complex data transformations."),
                    ("Indexing and Performance", "Indexes improve query performance significantly. MongoDB supports various index types including compound, geospatial, and text indexes.")
                },
                new[]
                {
                    ("MongoDB stores data in?", "Tables", "Documents", "Files", "Arrays only", "B"),
                    ("Documents are like?", "XML", "JSON", "CSV", "Binary", "B"),
                    ("MongoDB requires?", "Fixed schemas", "No predefined schemas", "Only tables", "Only keys", "B"),
                    ("CRUD stands for?", "Create Read Update Delete", "Copy Remove Update Define", "Clear Reset Update Drop", "Create Restore Upload Delete", "A"),
                    ("Indexes improve?", "Storage", "Query performance", "Colors", "Design", "B"),
                    ("MongoDB supports which index types?", "Only single field", "Multiple types", "No indexes", "Only numbers", "B")
                }
            ));

            // Course 31: Vue.js
            courses.Add(CreateCourse(
                "Vue.js",
                "Create reactive user interfaces with Vue.js.",
                new[]
                {
                    ("Vue Fundamentals", "Vue is a progressive framework for building UIs. Its reactive data binding automatically updates the DOM when data changes."),
                    ("Vue Components", "Single-file components combine template, script, and style. Props pass data down, while events communicate upward to parent components."),
                    ("Vue Router and Vuex", "Vue Router enables client-side navigation. Vuex provides centralized state management for complex applications with predictable state changes.")
                },
                new[]
                {
                    ("Vue is a?", "Database", "Progressive framework", "Language", "Protocol", "B"),
                    ("Reactive data binding updates?", "Nothing", "DOM automatically", "Manually", "Randomly", "B"),
                    ("Single-file components combine?", "Only code", "Template, script, style", "Just HTML", "Only CSS", "B"),
                    ("Props pass data which direction?", "Up", "Down", "Sideways", "Nowhere", "B"),
                    ("Vue Router enables?", "Database access", "Client-side navigation", "File storage", "Email sending", "B"),
                    ("Vuex provides?", "Styling", "State management", "Routing", "Animation", "B")
                }
            ));

            // Course 32: Kotlin Programming
            courses.Add(CreateCourse(
                "Kotlin Programming",
                "Modern programming with Kotlin for Android and beyond.",
                new[]
                {
                    ("Kotlin Syntax", "Kotlin is concise and expressive with null safety built-in. It's fully interoperable with Java and runs on the JVM."),
                    ("Kotlin Features", "Features include data classes, extension functions, coroutines for async programming, and smart casts that reduce boilerplate code."),
                    ("Android Development", "Kotlin is Google's preferred language for Android. It simplifies Android development with better syntax and modern language features.")
                },
                new[]
                {
                    ("Kotlin has built-in?", "Errors", "Null safety", "Bugs", "Crashes", "B"),
                    ("Kotlin is interoperable with?", "Python", "Java", "C++", "Ruby", "B"),
                    ("Data classes reduce?", "Performance", "Boilerplate code", "Security", "Speed", "B"),
                    ("Coroutines handle?", "Synchronous code", "Async programming", "Only loops", "Only variables", "B"),
                    ("Kotlin is preferred for?", "iOS", "Android", "Windows", "macOS", "B"),
                    ("Kotlin simplifies Android with?", "Complexity", "Better syntax", "More code", "Slower execution", "B")
                }
            ));

            // Course 33: Swift Programming
            courses.Add(CreateCourse(
                "Swift Programming",
                "Develop iOS and macOS applications with Swift.",
                new[]
                {
                    ("Swift Basics", "Swift is Apple's modern programming language. It emphasizes safety, performance, and expressive syntax for iOS and macOS development."),
                    ("Swift Features", "Optionals handle absence of values safely. Protocol-oriented programming, closures, and type inference make code cleaner and safer."),
                    ("SwiftUI", "SwiftUI is a declarative framework for building UIs. It uses a declarative syntax where UI updates automatically with state changes.")
                },
                new[]
                {
                    ("Swift is from?", "Google", "Apple", "Microsoft", "Amazon", "B"),
                    ("Swift emphasizes?", "Complexity", "Safety and performance", "Slowness", "Verbosity", "B"),
                    ("Optionals handle?", "Errors only", "Absence of values", "Only numbers", "Only strings", "B"),
                    ("SwiftUI is?", "Imperative", "Declarative", "Manual", "Complex", "B"),
                    ("SwiftUI UI updates?", "Manually", "Automatically", "Never", "Randomly", "B"),
                    ("Type inference makes code?", "Longer", "Cleaner", "Slower", "Buggy", "B")
                }
            ));

            // Course 34: Ruby on Rails
            courses.Add(CreateCourse(
                "Ruby on Rails",
                "Rapid web application development with Rails.",
                new[]
                {
                    ("Rails Philosophy", "Rails follows convention over configuration and Don't Repeat Yourself principles. It provides sensible defaults for rapid development."),
                    ("MVC Architecture", "Rails uses Model-View-Controller architecture. Models handle data, views present it, and controllers coordinate between them."),
                    ("Active Record", "Active Record is Rails' ORM for database interaction. It maps database tables to Ruby classes with intuitive query methods.")
                },
                new[]
                {
                    ("Rails follows?", "Complexity", "Convention over configuration", "No patterns", "Random structure", "B"),
                    ("DRY stands for?", "Do Repeat Yourself", "Don't Repeat Yourself", "Delete Ruby Yearly", "Deploy Rails Yesterday", "B"),
                    ("MVC stands for?", "Most Valuable Code", "Model View Controller", "Modern Visual Components", "Multiple Version Control", "B"),
                    ("Models handle?", "Only views", "Data", "Only styling", "Only routes", "B"),
                    ("Active Record is an?", "View", "ORM", "Controller", "Route", "B"),
                    ("ORM maps tables to?", "Nothing", "Classes", "Strings", "Numbers", "B")
                }
            ));

            // Course 35: Rust Programming
            courses.Add(CreateCourse(
                "Rust Programming",
                "Systems programming with memory safety in Rust.",
                new[]
                {
                    ("Rust Safety", "Rust ensures memory safety without garbage collection. Its ownership system prevents data races and null pointer dereferences at compile time."),
                    ("Ownership and Borrowing", "Ownership rules determine how memory is managed. Borrowing allows references to data without transferring ownership, ensuring safe concurrent access."),
                    ("Rust Performance", "Rust matches C/C++ performance with zero-cost abstractions. It's ideal for systems programming, web assembly, and embedded systems.")
                },
                new[]
                {
                    ("Rust ensures?", "Memory leaks", "Memory safety", "Slow execution", "Complex code", "B"),
                    ("Rust prevents data races at?", "Runtime", "Compile time", "Never", "Deploy time", "B"),
                    ("Ownership determines?", "Colors", "Memory management", "File names", "Network speed", "B"),
                    ("Borrowing allows?", "Deletion", "References without ownership", "Memory leaks", "Crashes", "B"),
                    ("Rust performance matches?", "Python", "C/C++", "JavaScript", "Ruby", "B"),
                    ("Zero-cost abstractions mean?", "Expensive", "No runtime overhead", "Slow code", "Complex syntax", "B")
                }
            ));

            // Course 36: Microservices Architecture
            courses.Add(CreateCourse(
                "Microservices Architecture",
                "Design scalable systems with microservices.",
                new[]
                {
                    ("Microservices Principles", "Microservices decompose applications into small, independent services. Each service owns its data and communicates via APIs or messaging."),
                    ("Service Communication", "Services communicate through REST, gRPC, or message queues. API gateways route requests, while service discovery locates service instances."),
                    ("Microservices Challenges", "Challenges include distributed transactions, data consistency, monitoring, and debugging. Circuit breakers prevent cascade failures.")
                },
                new[]
                {
                    ("Microservices are?", "Monolithic", "Small independent services", "Single applications", "No services", "B"),
                    ("Each service owns its?", "Nothing", "Data", "UI only", "Network only", "B"),
                    ("Services communicate via?", "Only files", "APIs or messaging", "Only database", "Only memory", "B"),
                    ("API gateways do what?", "Store data", "Route requests", "Break services", "Delete code", "B"),
                    ("Circuit breakers prevent?", "Success", "Cascade failures", "Fast execution", "Data storage", "B"),
                    ("Microservices face challenges with?", "Single database", "Distributed transactions", "Simple logic", "No communication", "B")
                }
            ));

            // Course 37: Terraform
            courses.Add(CreateCourse(
                "Terraform",
                "Infrastructure as Code with Terraform.",
                new[]
                {
                    ("Terraform Basics", "Terraform provisions infrastructure using declarative configuration files. It supports multiple cloud providers with a consistent workflow."),
                    ("Terraform Workflow", "The workflow includes init, plan, and apply commands. Plan previews changes before applying them to infrastructure."),
                    ("State Management", "Terraform tracks infrastructure state in state files. Remote state enables team collaboration and prevents conflicts.")
                },
                new[]
                {
                    ("Terraform uses?", "Imperative", "Declarative configuration", "No configuration", "Random config", "B"),
                    ("Terraform supports?", "One provider", "Multiple providers", "No providers", "Only AWS", "B"),
                    ("Plan command does what?", "Applies changes", "Previews changes", "Deletes everything", "Nothing", "B"),
                    ("Apply command does what?", "Plans only", "Applies changes", "Previews only", "Deletes state", "B"),
                    ("State files track?", "Nothing", "Infrastructure state", "Code only", "Logs only", "B"),
                    ("Remote state enables?", "Conflicts", "Team collaboration", "Data loss", "Complexity", "B")
                }
            ));

            // Course 38: Redis
            courses.Add(CreateCourse(
                "Redis",
                "In-memory data structure store and cache.",
                new[]
                {
                    ("Redis Fundamentals", "Redis is an in-memory key-value store supporting various data structures. It's extremely fast and used for caching, sessions, and real-time analytics."),
                    ("Redis Data Structures", "Redis supports strings, lists, sets, sorted sets, hashes, and more. Each structure has specialized commands for efficient operations."),
                    ("Redis Persistence", "Redis can persist data to disk with snapshots or append-only files. Replication and clustering provide high availability and scalability.")
                },
                new[]
                {
                    ("Redis is a?", "Disk database", "In-memory store", "File system", "Network protocol", "B"),
                    ("Redis is used for?", "Only storage", "Caching and sessions", "Only files", "Only logs", "B"),
                    ("Redis supports which data structure?", "Only strings", "Multiple structures", "Only numbers", "Only booleans", "B"),
                    ("Sorted sets are?", "Unordered", "Ordered", "Random", "Fixed", "B"),
                    ("Redis can persist with?", "Nothing", "Snapshots or AOF", "Only memory", "No persistence", "B"),
                    ("Clustering provides?", "Single node", "Scalability", "Slowness", "Complexity only", "B")
                }
            ));

            // Course 39: Elasticsearch
            courses.Add(CreateCourse(
                "Elasticsearch",
                "Distributed search and analytics engine.",
                new[]
                {
                    ("Search Fundamentals", "Elasticsearch is built on Apache Lucene for full-text search. It indexes documents for fast retrieval and supports complex queries."),
                    ("Indexing and Queries", "Documents are indexed with inverted indices for speed. Query DSL provides powerful search capabilities including fuzzy matching and aggregations."),
                    ("Scalability", "Elasticsearch scales horizontally with sharding. It distributes data across nodes, providing fault tolerance and high throughput.")
                },
                new[]
                {
                    ("Elasticsearch is for?", "Only storage", "Search and analytics", "Gaming", "Graphics", "B"),
                    ("Elasticsearch uses?", "MySQL", "Apache Lucene", "PostgreSQL", "MongoDB", "B"),
                    ("Documents are indexed with?", "Forward indices", "Inverted indices", "No indices", "Random indices", "B"),
                    ("Query DSL provides?", "Limited search", "Powerful search", "No search", "Manual search", "B"),
                    ("Elasticsearch scales?", "Vertically only", "Horizontally", "Not at all", "Randomly", "B"),
                    ("Sharding provides?", "Single node", "Fault tolerance", "Data loss", "Slowness", "B")
                }
            ));

            // Course 40: Flask Framework
            courses.Add(CreateCourse(
                "Flask Framework",
                "Lightweight web development with Python Flask.",
                new[]
                {
                    ("Flask Basics", "Flask is a micro web framework for Python. It's minimal and flexible, perfect for small to medium applications and APIs."),
                    ("Routing and Views", "Flask routes map URLs to view functions. Templates use Jinja2 for dynamic HTML generation with Python expressions."),
                    ("Flask Extensions", "Extensions add functionality like database integration, forms, authentication, and REST APIs. Flask-SQLAlchemy and Flask-Login are popular choices.")
                },
                new[]
                {
                    ("Flask is a?", "Full framework", "Micro framework", "Database", "Language", "B"),
                    ("Flask is written in?", "JavaScript", "Python", "Ruby", "Java", "B"),
                    ("Routes map URLs to?", "Databases", "View functions", "Files", "Networks", "B"),
                    ("Templates use?", "Django", "Jinja2", "React", "Angular", "B"),
                    ("Flask-SQLAlchemy provides?", "Routing", "Database integration", "Only HTML", "Only CSS", "B"),
                    ("Extensions add?", "Complexity", "Functionality", "Errors", "Slowness", "B")
                }
            ));

            // Course 41: Django Framework
            courses.Add(CreateCourse(
                "Django Framework",
                "Full-featured web framework for Python.",
                new[]
                {
                    ("Django Architecture", "Django follows the MTV (Model-Template-View) pattern. It includes an ORM, admin interface, authentication, and more out of the box."),
                    ("Django ORM", "Django's ORM abstracts database operations. Models define schema, and QuerySets provide a powerful API for database queries."),
                    ("Django Admin", "The admin interface provides automatic CRUD operations for models. It's customizable and saves development time for back-office needs.")
                },
                new[]
                {
                    ("Django follows?", "MVC", "MTV pattern", "No pattern", "Random structure", "B"),
                    ("Django includes?", "Only routing", "ORM and admin", "Just templates", "Only views", "B"),
                    ("MTV stands for?", "Most Template View", "Model Template View", "Modern Tech Vision", "Multiple Test Versions", "B"),
                    ("QuerySets provide?", "Random data", "Powerful query API", "No queries", "Only inserts", "B"),
                    ("Admin interface provides?", "Only viewing", "CRUD operations", "No functionality", "Just styling", "B"),
                    ("Admin interface is?", "Fixed", "Customizable", "Non-functional", "Complex only", "B")
                }
            ));

            // Course 42: Go Programming
            courses.Add(CreateCourse(
                "Go Programming",
                "Build efficient concurrent applications with Go.",
                new[]
                {
                    ("Go Fundamentals", "Go is a statically typed, compiled language with simple syntax. It emphasizes readability, simplicity, and fast compilation."),
                    ("Concurrency in Go", "Goroutines are lightweight threads managed by Go runtime. Channels enable safe communication between goroutines without shared memory."),
                    ("Go for Services", "Go excels at building web services, APIs, and microservices. Its standard library includes robust HTTP, JSON, and networking support.")
                },
                new[]
                {
                    ("Go is?", "Interpreted", "Compiled", "Scripted", "Assembled", "B"),
                    ("Go emphasizes?", "Complexity", "Simplicity", "Verbosity", "Obscurity", "B"),
                    ("Goroutines are?", "Heavy threads", "Lightweight threads", "Processes", "Services", "B"),
                    ("Channels enable?", "Data races", "Safe communication", "Memory leaks", "Crashes", "B"),
                    ("Go excels at?", "Desktop apps", "Web services", "Gaming", "Graphics", "B"),
                    ("Go standard library includes?", "Only files", "HTTP and networking", "Just math", "Only strings", "B")
                }
            ));

            // Course 43: PostgreSQL
            courses.Add(CreateCourse(
                "PostgreSQL",
                "Advanced open-source relational database.",
                new[]
                {
                    ("PostgreSQL Features", "PostgreSQL is a powerful open-source RDBMS. It supports ACID transactions, complex queries, JSON, and full-text search."),
                    ("Advanced SQL", "PostgreSQL supports window functions, CTEs, and advanced indexing. It handles complex analytical queries efficiently."),
                    ("Performance Tuning", "Optimization includes query analysis with EXPLAIN, index selection, and configuration tuning. Partitioning helps manage large tables.")
                },
                new[]
                {
                    ("PostgreSQL is?", "Closed-source", "Open-source", "Commercial only", "Not a database", "B"),
                    ("ACID ensures?", "Speed only", "Transaction reliability", "Random behavior", "Data loss", "B"),
                    ("PostgreSQL supports?", "Only SQL", "JSON and full-text", "Only numbers", "No queries", "B"),
                    ("CTEs are?", "Errors", "Common Table Expressions", "Code Templates", "Connection Types", "B"),
                    ("EXPLAIN helps with?", "Inserting data", "Query analysis", "Deleting tables", "Creating users", "B"),
                    ("Partitioning helps with?", "Small tables", "Large tables", "No tables", "Temporary tables", "B")
                }
            ));

            // Course 44: Sass/SCSS
            courses.Add(CreateCourse(
                "Sass/SCSS",
                "Advanced CSS with Sass preprocessing.",
                new[]
                {
                    ("Sass Basics", "Sass extends CSS with variables, nesting, and mixins. It compiles to standard CSS for browser compatibility."),
                    ("Sass Features", "Variables store reusable values. Mixins create reusable style blocks. Partials and imports organize large stylesheets."),
                    ("Advanced Sass", "Functions perform calculations. Control directives like @if and @for enable conditional and iterative styling. Extends share styles between selectors.")
                },
                new[]
                {
                    ("Sass extends?", "JavaScript", "CSS", "HTML", "Python", "B"),
                    ("Sass compiles to?", "JavaScript", "Standard CSS", "HTML", "JSON", "B"),
                    ("Variables store?", "Random values", "Reusable values", "Nothing", "Errors", "B"),
                    ("Mixins create?", "Errors", "Reusable style blocks", "Databases", "Networks", "B"),
                    ("Partials help with?", "Breaking code", "Organizing stylesheets", "Deleting styles", "Slowing rendering", "B"),
                    ("@if is a?", "Variable", "Control directive", "Mixin", "Function", "B")
                }
            ));

            // Course 45: WordPress Development
            courses.Add(CreateCourse(
                "WordPress Development",
                "Custom WordPress themes and plugins.",
                new[]
                {
                    ("WordPress Basics", "WordPress is a popular CMS powering millions of websites. It uses PHP and MySQL with themes for appearance and plugins for functionality."),
                    ("Theme Development", "Themes control site appearance using template files. The template hierarchy determines which file displays each page type."),
                    ("Plugin Development", "Plugins extend WordPress with hooks and filters. Actions run code at specific points, filters modify data before output.")
                },
                new[]
                {
                    ("WordPress is a?", "Language", "CMS", "Database", "Framework", "B"),
                    ("WordPress uses?", "Python", "PHP and MySQL", "Java", "Ruby", "B"),
                    ("Themes control?", "Functionality", "Appearance", "Database", "Network", "B"),
                    ("Template hierarchy determines?", "Speed", "Which file displays", "Colors", "Database", "B"),
                    ("Plugins extend WordPress with?", "Only CSS", "Hooks and filters", "Just HTML", "Only images", "B"),
                    ("Actions run code at?", "Random times", "Specific points", "Never", "Only on errors", "B")
                }
            ));

            // Course 46: TypeScript
            courses.Add(CreateCourse(
                "TypeScript",
                "JavaScript with static typing for better code.",
                new[]
                {
                    ("TypeScript Basics", "TypeScript adds static typing to JavaScript. It catches errors at compile time and improves IDE support with autocomplete and refactoring."),
                    ("Type System", "TypeScript supports primitive types, interfaces, generics, and union types. Type inference reduces verbosity while maintaining safety."),
                    ("Advanced Types", "Advanced features include mapped types, conditional types, and type guards. These enable expressive, type-safe patterns.")
                },
                new[]
                {
                    ("TypeScript adds to JavaScript?", "Nothing", "Static typing", "Errors", "Complexity only", "B"),
                    ("TypeScript catches errors when?", "Runtime", "Compile time", "Never", "Deploy time", "B"),
                    ("Interfaces define?", "Functions only", "Object shapes", "Only arrays", "Only numbers", "B"),
                    ("Type inference reduces?", "Safety", "Verbosity", "Speed", "Accuracy", "B"),
                    ("Generics enable?", "Type errors", "Reusable components", "Slow code", "Memory leaks", "B"),
                    ("Type guards help with?", "Breaking types", "Narrowing types", "Expanding types", "Deleting types", "B")
                }
            ));

            // Course 47: RabbitMQ
            courses.Add(CreateCourse(
                "RabbitMQ",
                "Message queuing for distributed systems.",
                new[]
                {
                    ("Message Queue Basics", "RabbitMQ is a message broker implementing AMQP protocol. It enables asynchronous communication between services through message queues."),
                    ("Exchange Types", "Exchanges route messages to queues. Types include direct (routing key), fanout (broadcast), topic (pattern matching), and headers."),
                    ("Reliability", "RabbitMQ ensures message delivery with acknowledgments, persistence, and publisher confirms. Dead letter exchanges handle failed messages.")
                },
                new[]
                {
                    ("RabbitMQ is a?", "Database", "Message broker", "Web server", "File system", "B"),
                    ("RabbitMQ implements?", "HTTP", "AMQP protocol", "FTP", "SMTP", "B"),
                    ("Exchanges route messages to?", "Users", "Queues", "Files", "Networks", "B"),
                    ("Fanout exchanges do what?", "Route specifically", "Broadcast", "Delete messages", "Store messages", "B"),
                    ("Acknowledgments ensure?", "Speed", "Message delivery", "Data loss", "Errors", "B"),
                    ("Dead letter exchanges handle?", "Success", "Failed messages", "Fast messages", "All messages", "B")
                }
            ));

            // Course 48: Apache Kafka
            courses.Add(CreateCourse(
                "Apache Kafka",
                "Distributed streaming platform for real-time data.",
                new[]
                {
                    ("Kafka Architecture", "Kafka is a distributed streaming platform. Producers publish messages to topics, consumers read from topics, and brokers store data."),
                    ("Topics and Partitions", "Topics organize messages by category. Partitions enable parallelism and ordering within partitions. Replication provides fault tolerance."),
                    ("Stream Processing", "Kafka Streams processes real-time data streams. It supports stateful operations, windowing, and exactly-once semantics.")
                },
                new[]
                {
                    ("Kafka is a?", "Database", "Streaming platform", "Web framework", "File system", "B"),
                    ("Producers do what?", "Consume", "Publish messages", "Delete", "Store only", "B"),
                    ("Topics organize messages by?", "Size", "Category", "Color", "Speed", "B"),
                    ("Partitions enable?", "Single thread", "Parallelism", "Slowness", "Complexity", "B"),
                    ("Replication provides?", "Single copy", "Fault tolerance", "Data loss", "Slower speed", "B"),
                    ("Kafka Streams processes?", "Historical data", "Real-time streams", "No data", "Static files", "B")
                }
            ));

            // Course 49: Jenkins
            courses.Add(CreateCourse(
                "Jenkins",
                "Continuous integration and automation server.",
                new[]
                {
                    ("Jenkins Basics", "Jenkins automates building, testing, and deploying software. Pipelines define workflows as code using Groovy syntax."),
                    ("Pipeline as Code", "Jenkinsfiles store pipeline definitions in version control. Declarative and scripted pipelines offer different syntax styles."),
                    ("Plugins and Integration", "Jenkins' plugin ecosystem extends functionality. It integrates with Git, Docker, Kubernetes, and testing frameworks.")
                },
                new[]
                {
                    ("Jenkins automates?", "Only testing", "Build, test, deploy", "Just documentation", "Only monitoring", "B"),
                    ("Pipelines use which syntax?", "Python", "Groovy", "Ruby", "Java only", "B"),
                    ("Jenkinsfiles store pipelines in?", "Database", "Version control", "Memory", "Network", "B"),
                    ("Declarative pipelines are?", "Complex only", "Structured syntax", "Random", "Manual", "B"),
                    ("Jenkins uses what for extensions?", "Nothing", "Plugins", "Only core", "No extensions", "B"),
                    ("Jenkins integrates with?", "Nothing", "Git and Docker", "Only files", "Just logs", "B")
                }
            ));

            // Course 50: Ethical Hacking
            courses.Add(CreateCourse(
                "Ethical Hacking",
                "Security testing and penetration testing fundamentals.",
                new[]
                {
                    ("Ethical Hacking Basics", "Ethical hackers identify vulnerabilities before malicious actors do. They follow legal and ethical guidelines with proper authorization."),
                    ("Penetration Testing", "Pen testing simulates attacks to find weaknesses. Phases include reconnaissance, scanning, exploitation, and reporting findings."),
                    ("Security Tools", "Tools include Nmap for scanning, Metasploit for exploitation, Wireshark for packet analysis, and Burp Suite for web testing.")
                },
                new[]
                {
                    ("Ethical hackers identify?", "Nothing", "Vulnerabilities", "Features", "Designs", "B"),
                    ("Ethical hacking requires?", "No permission", "Authorization", "Malicious intent", "Random access", "B"),
                    ("Pen testing simulates?", "Normal use", "Attacks", "Backups", "Updates", "B"),
                    ("Reconnaissance involves?", "Exploitation", "Information gathering", "Reporting only", "Deleting data", "B"),
                    ("Nmap is used for?", "Editing", "Scanning", "Design", "Gaming", "B"),
                    ("Wireshark analyzes?", "Code", "Network packets", "Images", "Audio", "B")
                }
            ));

            context.Courses.AddRange(courses);
            context.SaveChanges();
        }

        private static Course CreateCourse(string name, string description,
            (string name, string content)[] modules,
            (string question, string optA, string optB, string optC, string optD, string answer)[] questions)
        {
            var course = new Course
            {
                Name = name,
                Description = description,
                Modules = new List<Module>()
            };

            for (int i = 0; i < modules.Length; i++)
            {
                var module = new Module
                {
                    Name = modules[i].name,
                    Content = modules[i].content,
                    Course = course,
                    Quizzes = new List<Quiz>()
                };

                var quiz = new Quiz
                {
                    Title = $"{modules[i].name} Quiz",
                    Module = module,
                    Questions = new List<Question>()
                };

                // Add 2 questions per module
                for (int j = i * 2; j < (i * 2) + 2 && j < questions.Length; j++)
                {
                    quiz.Questions.Add(new Question
                    {
                        Text = questions[j].question,
                        OptionA = questions[j].optA,
                        OptionB = questions[j].optB,
                        OptionC = questions[j].optC,
                        OptionD = questions[j].optD,
                        CorrectAnswer = questions[j].answer,
                        Quiz = quiz
                    });
                }

                module.Quizzes.Add(quiz);
                course.Modules.Add(module);
            }

            return course;
        }
    }
}
