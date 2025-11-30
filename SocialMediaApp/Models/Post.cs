// Post.cs

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// These are general 'import' statements for core C# libraries (like 'import { ... } from "..."').
// Since this is a simple data model, only 'using System;' is strictly necessary for Guid and DateTime.

namespace SocialApp.Models
{
    // Analogy: The 'namespace' is a logical container for related code, similar to how 
    // a main module or parent folder organizes your JavaScript files (e.g., 'src/models').
    // It prevents naming conflicts across large projects.

    public class Post
    {
        // Analogy: This defines the blueprint for a 'Post' object.
        // Similar to a **JavaScript Class** or a **TypeScript Interface** (like 'interface Post { ... }').

        public string Id { get; set; } = Guid.NewGuid().ToString();
        // Analogy: This is a **property** of the Post object.
        // - `public string Id`: Defines a public property named 'Id' that holds a string value.
        // - `{ get; set; }`: These are C# shorthand for a property with a public **getter** and **setter** (allowing you to read and write the value).
        // - `= Guid.NewGuid().ToString()`: This is the **default value**. When a new Post object is created, the Id is automatically assigned a unique string (a GUID).
        // JS Analogy: `id: string = crypto.randomUUID();` or a default value set in a constructor:
        // `constructor() { this.id = generateUniqueId(); }`

        public string Author { get; set; }
        // Analogy: A property to store the author's name/ID (e.g., `author: string`).
        // JS Analogy: `author: string;`

        public string Content { get; set; }
        // Analogy: A property to store the post's text (e.g., `content: string`).
        // JS Analogy: `content: string;`

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        // Analogy: A property to store when the post was created.
        // - `DateTime`: The C# type for date and time.
        // - `= DateTime.UtcNow`: The **default value** is set to the current time in Coordinated Universal Time (UTC) when the object is instantiated.
        // JS Analogy: `timestamp: Date = new Date();`
    }
}