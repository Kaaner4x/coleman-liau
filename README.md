# Coleman-Liau Readability Index

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Language](https://img.shields.io/badge/Language-C%23-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

A lightweight C# console application that estimates the U.S. reading grade level of any given text using the **Coleman-Liau Index**.

---

## 📖 What is the Coleman-Liau Index?

The **Coleman-Liau Index** is a readability metric designed to gauge how easy or difficult a text is to understand. Unlike syllable-based formulas (such as Flesch-Kincaid), it relies strictly on character counts, making it fast and straightforward to compute programmatically.

The formula is defined as:

$$\text{index} = 0.0588 \times L - 0.296 \times S - 15.8$$

Where:
- **$L$** is the average number of letters per 100 words: $L = \frac{\text{letters}}{\text{words}} \times 100$
- **$S$** is the average number of sentences per 100 words: $S = \frac{\text{sentences}}{\text{words}} \times 100$

The rounded index maps to a U.S. grade level:

| Computed Index (Rounded) | Output | Reading Level |
| :--- | :--- | :--- |
| `< 1` | `Before Grade 1` | Pre-elementary |
| `1` – `15` | `Grade {n}` | Elementary through college |
| `>= 16` | `Grade 16+` | Senior college / graduate level |

---

## 📁 Project Structure

```text
coleman-liau/
├── src/
│   ├── Program.cs           # Main entry point and Coleman-Liau calculation logic
│   └── Readability.csproj   # .NET 10 console project configuration
├── Readability.slnx         # Solution file
├── README.md                # Project documentation
└── LICENSE                  # MIT License
```

---

## 🚀 Getting Started

### Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or later

### Installation & Running

1. **Clone the repository:**
   ```bash
   git clone https://github.com/Kaaner4x/coleman-liau.git
   cd coleman-liau
   ```

2. **Build the solution:**
   ```bash
   dotnet build
   ```

3. **Run the application:**
   ```bash
   dotnet run --project src/Readability.csproj
   ```

4. **Enter your text** at the prompt and press `Enter` to view the calculated grade level.

---

## 💡 Example Usage

```text
Enter the text: One fish. Two fish. Red fish. Blue fish.
Before Grade 1
```

```text
Enter the text: When he was nearly thirteen, my brother Jem got his arm badly broken at the elbow.
Grade 6
```

```text
Enter the text: A large class of computational problems involve the determination of properties of graphs, digraphs, integers, arrays of integers, finite families of finite sets, boolean formulas and elements of other countable domains.
Grade 16+
```

---

## ⚙️ How It Works

When a non-empty text is provided, the program performs three passes over the input:

1. **Letter Counting (`CountLetter`):** Counts all Unicode letter characters using `char.IsLetter`.
2. **Word Counting (`CountWord`):** Counts space-delimited words in the text.
3. **Sentence Counting (`CountSentence`):** Counts sentence-ending punctuation marks (`.`, `!`, `?`).

It then computes $L$, $S$, and the Coleman-Liau index, rounds the result with `Math.Round`, and prints the corresponding grade band.

---

## 📄 License

This project is licensed under the **MIT License**. See the [LICENSE](LICENSE) file for details.
