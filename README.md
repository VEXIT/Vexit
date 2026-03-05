|              |                                                     |
| ------------ | --------------------------------------------------- |
| Copyright    | © 2026 VEXIT , Tomorrow is today... , www.vexit.com |
| Author       | Vex Tatarevic                                       |
| Date Created | 2026-03-04                                          |
| Date Updated |                                                     |

# Vexit

This is a minimal cut-down version of the core Vexit library project, containing only the functionality used by our public (open source) libraries.


## Create Vexit Solution

If you are downloading multiple Vexit projects and want to build them at once , it is easier to create a solution file and add all the projects to it.

Here is example of how to create a solution file and add all the projects to it:


```bash
# Create solution
dotnet new sln --name Vexit                   # Create solution file in the root of your workspace
dotnet sln Vexit.sln add Vexit/src            # Add Vexit project to solution
dotnet sln Vexit.sln add Vexit.SSH/src        # Add Vexit.SSH project to solution
dotnet sln Vexit.sln add Vexit.Logging/src    # Add Vexit.Logging project to solution
dotnet sln Vexit.sln add Vexit.CliEngine/src  # Add Vexit.CliEngine project to solution
dotnet sln Vexit.sln add Vexit.FlowEngine/src # Add Vexit.FlowEngine project to solution

# Build solution
dotnet build Vexit.sln
```

