# Text File Statistics Analyzer

A .NET console application that reads a text file and provides comprehensive statistics about its content.

## Features

The application analyzes text files and provides the following statistics:

### Character Statistics
- Total character count
- Character count (excluding spaces)
- Space count

### Word Statistics
- Total word count
- Average word length
- Longest word in the file

### Structure Statistics
- Total lines
- Non-empty lines
- Paragraph count
- Sentence count

### Frequency Analysis
- Most common words (with more than 3 letters)

## Usage

### Running the Application

```bash
dotnet run <filepath>
```

### Example

```bash
dotnet run sample.txt
```

### Without Arguments

If you run the application without providing a file path, it will display usage instructions:

```bash
dotnet run
```

## Sample Output

```
=== Text File Statistics Analyzer ===

File: sample.txt
Path: /path/to/sample.txt
--------------------------------------------------

📊 CHARACTER STATISTICS
  Total characters:          1,230
  Characters (no spaces):    1,042
  Spaces:                    188

📝 WORD STATISTICS
  Total words:               191
  Average word length:       5.26 characters
  Longest word:              collaboration

📄 STRUCTURE STATISTICS
  Total lines:               11
  Non-empty lines:           6
  Paragraphs:                6
  Sentences:                 14

🔤 MOST COMMON WORDS (>3 letters)
  code                     6 times
  programming              4 times
  that                     4 times
  your                     4 times
  every                    3 times

--------------------------------------------------
✅ Analysis complete!
```

## Building the Application

To build the application:

```bash
dotnet build
```

To run the built executable:

```bash
dotnet run --no-build <filepath>
```

## Requirements

- .NET SDK (version 6.0 or later)

## Testing

A sample text file (`sample.txt`) is included in the project for testing purposes.

## How It Works

The application uses:
- **Regular Expressions** for pattern matching (words, sentences)
- **LINQ** for data analysis and aggregation
- **File I/O** operations to read the file content
- **String manipulation** methods for text processing

## Customization

You can modify the following in [Program.cs](Program.cs):
- Change the minimum word length for frequency analysis (currently 3 letters)
- Adjust the number of most common words displayed (currently 5)
- Add new statistics or metrics
- Modify the output format
