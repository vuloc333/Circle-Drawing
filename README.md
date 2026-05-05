# Arc Drawer Application

A C# WinForms application for drawing circular arcs based on 3 input points, following SOLID principles and OOP best practices.

## Architecture

### SOLID Principles Applied

- **Single Responsibility Principle**: Each class has one reason to change
  - `ArcCalculator` only calculates arcs
  - `CoordinateTransformer` only handles coordinate transformations
  - `ArcGraphicsRenderer` only handles rendering

- **Open/Closed Principle**: Extensible through interfaces without modifying existing code
  - New renderers can implement `IGraphicsRenderer`
  - New calculators can implement `IArcCalculator`

- **Liskov Substitution Principle**: All implementations can be substituted for their interfaces

- **Interface Segregation Principle**: Small, focused interfaces
  - `IArcCalculator` only has arc calculation
  - `IGraphicsRenderer` only has single Render method

- **Dependency Inversion Principle**: Depend on abstractions, not concretions
  - `MainForm` depends on `IArcCalculator`, `ICoordinateTransformer`, `IGraphicsRenderer`
  - `ArcGraphicsRenderer` depends on `ICoordinateTransformer`

## Project Structure

```
ArcDrawer/
├── Interfaces/
│   ├── IArcCalculator.cs       # Arc calculation interface
│   ├── ICoordinateTransformer.cs # Coordinate transformation interface
│   └── IGraphicsRenderer.cs    # Graphics rendering interface
├── Models/
│   ├── Arc.cs                  # Arc record model
│   └── Point2D.cs              # 2D point record model
├── Services/
│   ├── ArcCalculator.cs        # Arc calculation implementation
│   ├── CoordinateTransformer.cs # Coordinate transformation implementation
│   └── ArcGraphicsRenderer.cs  # Graphics rendering implementation
├── UI/
│   └── MainForm.cs             # Main application form
└── Program.cs                  # Application entry point
```

## Features

- Input 3 points (start, end, third) to define a circular arc
- Automatic calculation of circle center and radius
- Visual rendering with coordinate system
- Point labels and information panel
- Auto-scaling to fit the drawing area
- Example data button for quick testing

## How to Use

1. Enter X and Y coordinates for:
   - Start Point: beginning of the arc
   - End Point: end of the arc
   - 3rd Point: any point on the circle to define the arc direction
2. Click "Draw Arc" to render
3. Use "Example" to load sample data
4. Use "Clear" to reset all values

## Running Tests

```bash
dotnet test ArcDrawer.Tests/ArcDrawer.Tests.csproj
```

## Mathematical Formula

The circle center is calculated from 3 points using:

```
ux = ((x1²+y1²)(y2-y3) + (x2²+y2²)(y3-y1) + (x3²+y3²)(y1-y2)) / d
uy = ((x1²+y1²)(x3-x2) + (x2²+y2²)(x1-x3) + (x3²+y3²)(x2-x1)) / d

where d = 2(x1(y2-y3) + x2(y3-y1) + x3(y1-y2))
```

Radius = distance from center to any point

## Build & Run

```bash
dotnet build
dotnet run --project ArcDrawer
```
