# Coleman-Liau Index 📚

A simple yet effective C# console application that calculates the reading level of a given text using the **Coleman-Liau Index**.

## 📖 What is the Coleman-Liau Index?

The **Coleman-Liau Index** is a readability test designed to gauge the understandability of a text. Unlike other readability tests that rely on syllables per word, the Coleman-Liau index relies on the number of characters, making it easier to calculate programmatically.

The algorithm works as follows, using this formula:
`index = 0.0588 * L - 0.296 * S - 15.8`

- **L** is the average number of letters per 100 words in the text.
- **S** is the average number of sentences per 100 words in the text.
- The resulting index corresponds to the U.S. grade level required to understand the text.

## 🎯 Project Purpose

The main objective of this project is to implement the **Coleman-Liau Index** in C# and determine the reading grade level of a text inputted by the user.

When a user inputs a text, the application:
1. **Analyzes** the text by counting the total number of letters, words, and sentences.
2. **Calculates** the reading grade level according to the Coleman-Liau formula.
3. **Outputs** the result as a U.S. grade level (e.g., "Grade 8", "Grade 16+" for senior college level or higher, or "Before Grade 1").

## 🚀 How to Run

Follow these steps to run the application on your local machine:

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download) must be installed on your system.

### Steps
1. **Clone the repository** (or download the source code):
   ```bash
   git clone <repository-url>
   ```
2. **Navigate to the project directory**:
   ```bash
   cd Readability
   ```
3. **Run the application**:
   ```bash
   dotnet run
   ```
4. **Usage**: The console will prompt you to enter a text. Type or paste your text and press "Enter" to see the evaluated reading grade level.

## 📄 License

This project is licensed under the [MIT License](LICENSE). See the `LICENSE` file for details.
