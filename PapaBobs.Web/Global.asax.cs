using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

// also known as: PapaBobs.Presentation (Presentation Layer) or PapaBobs.Presentation
// also known as: PapaBobs.Web (Web Layer) or PapaBobs.Web

// We will add references to the other layers in this project so that we can use their functionality
// and this will refer to the other layers in the solution, which are: PapaBobs.Domain and PapaBobs.DTO

namespace PapaBobs.Web
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            Console.WriteLine("Starting application...");
            Console.WriteLine("I'm excited to learn about Git and GitHub in Visual Studio!");
            Console.WriteLine("Adding my new change");
            Console.WriteLine("My first commit on the new feature branch");
            Console.WriteLine("Commit A");
            Console.WriteLine("Commit B");
            Console.WriteLine("Commit C - cherry pick");

        }
    }
}