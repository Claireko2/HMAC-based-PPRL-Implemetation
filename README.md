# Privacy-Preserving Record Linkage (PPRL)

## Project Overview

This project demonstrates the implementation of **Privacy-Preserving Record Linkage (PPRL)** within an ASP.NET Core MVC application.

The objective is to identify matching client records across two organizational datasets without directly comparing or exchanging raw personally identifiable information (PII) during the matching stage.

The implementation uses HMAC-SHA256, composite identifiers, data normalization, and deterministic token matching. It also includes a controlled privacy leakage demonstration to evaluate the potential risks associated with successful record linkage.

This project was developed as part of the **COMP 8171 Database Security** course at the British Columbia Institute of Technology (BCIT).

## Project Objectives

- Implement a cryptographic approach to privacy-preserving record linkage.
- Identify exact and partial matching records across organizational datasets.
- Evaluate the impact of inconsistent personal information on matching performance.
- Integrate PPRL into an existing secure database application.
- Investigate potential identity and attribute disclosure risks.
- Explore architectural improvements for privacy-preserving data integration.

## Technology Stack

| Component | Technology |
|---|---|
| Programming Language | C# |
| Application Framework | ASP.NET Core MVC (.NET 9) |
| Frontend | Razor Views, HTML, CSS, Bootstrap |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Token Generation | HMAC-SHA256 |
| Data Encryption | AES-GCM |
| Authentication | ASP.NET Core Identity |
| Authorization | Role-Based Access Control (RBAC) |
| Secret Management | ASP.NET Core User Secrets |

## System Architecture

The application simulates two organizations with separate logical client datasets within a single database environment.

```mermaid
flowchart LR
    A["Organization A<br/>People + Clients"]
    B["Organization B<br/>PartnerClientRecords"]

    A --> C["PPRL Token Service"]
    B --> C

    C --> D["Data Normalization"]
    D --> E["Composite Identifiers"]
    E --> F["HMAC-SHA256"]
    F --> G["PprlTokenRecords"]
    G --> H["Matching Controller"]
    H --> I["Razor View"]
```

### Organization A

Uses the existing client database, including the following tables:

- People
- Clients
- ClientServices
- Services
- Employees

### Organization B

Uses a newly created `PartnerClientRecords` table to simulate an external organization's client dataset.

### PPRL Token Storage

The `PprlTokenRecords` table stores the generated tokens and their associated source identifiers.

| Column | Description |
|---|---|
| ID | Unique identifier of the token record |
| SourceSystem | Identifies the source organization |
| SourceRecordID | Original client record identifier |
| EmailDobToken | HMAC token generated from email and date of birth |
| PhoneDobToken | HMAC token generated from phone number and date of birth |
| NameDobToken | HMAC token generated from name and date of birth |

## PPRL Implementation

### 1. Data Normalization

Personal identifiers are normalized before token generation to reduce inconsistencies caused by differences in data formatting.

The normalization process includes:

- Email address normalization
- Phone number normalization
- Name normalization
- Date of birth standardization

### 2. Composite Identifier Generation

Three composite identifiers are generated for each client record.

| Token | Composite Identifier |
|---|---|
| Token 1 | Email + Date of Birth |
| Token 2 | Phone Number + Date of Birth |
| Token 3 | Name + Date of Birth |

Using multiple composite identifiers allows the system to identify potential matching records even when some personal information differs between organizations.

### 3. HMAC-SHA256 Token Generation

HMAC-SHA256 combines a secret key with the SHA-256 hash function to generate a fixed-length, 256-bit message authentication code.

Both organizations use the same secret key and normalization rules to generate comparable tokens.

```text
Normalized Personal Information
              |
              v
     Composite Identifier
              |
              v
   HMAC-SHA256 + Secret Key
              |
              v
      256-bit HMAC Token
              |
              v
  64-character Hexadecimal String
```

Identical normalized inputs processed with the same secret key produce identical tokens.

Unlike encryption, HMAC does not provide a decryption mechanism. The matching process relies on token equality rather than recovering the original personal information.

### 4. Record Matching

The matching controller compares the corresponding tokens of each client record from Organization A against each client record from Organization B.

The matching score is calculated as the number of identical composite identifier tokens.

```text
Matching Score =
    EmailDobMatch
  + PhoneDobMatch
  + NameDobMatch
```

Each matching token contributes one point.

| Matching Score | Classification |
|---|---|
| 3/3 | Exact Match |
| 2/3 | Partial Match |
| 1/3 | Partial Match |
| 0/3 | Nonmatching Pair |

Partial matches are treated as potential candidates rather than definitive identity matches.

## Experimental Results

The baseline experiment uses synthetic client data with intentionally designed variations in personal identifiers.

### Dataset Overview

| Metric | Count |
|---|---:|
| Organization A records | 17 |
| Organization B records | 10 |
| Total source records | 27 |
| Maximum generated HMAC tokens | 81 |
| Total cross-organization record comparisons | 170 |

### Matching Results

| Client | Partner Record | Email + DOB | Phone + DOB | Name + DOB | Score |
|---|---|---|---|---|---|
| Alice | P101 | Yes | Yes | Yes | 3/3 |
| Brian | P102 | Yes | Yes | Yes | 3/3 |
| David | P103 | Yes | No | No | 1/3 |
| Emily | P104 | No | Yes | No | 1/3 |
| Frank | P105 | No | No | Yes | 1/3 |

### Matching Distribution

| Classification | Count |
|---|---:|
| Exact matching pairs | 2 |
| Partial matching pairs | 3 |
| Nonmatching pairs | 165 |
| Total record pairs | 170 |

### Matching Threshold Evaluation

Different matching thresholds were evaluated against the five known matching pairs in the synthetic dataset.

| Metric | Threshold ≥ 1 | Threshold ≥ 2 | Threshold = 3 |
|---|---:|---:|---:|
| True Positives | 5 | 2 | 2 |
| False Positives | 0 | 0 | 0 |
| False Negatives | 0 | 3 | 3 |
| True Negatives | 165 | 165 | 165 |
| Precision | 100% | 100% | 100% |
| Recall | 100% | 40% | 40% |
| F1 Score | 100% | 57.14% | 57.14% |

The results demonstrate the trade-off between strict matching requirements and matching coverage.

These results are specific to the small, controlled synthetic dataset and should not be interpreted as evidence of equivalent performance on real-world datasets.

## Privacy Leakage Demonstration

Although HMAC-SHA256 protects personal identifiers during record matching, successful record linkage may introduce additional privacy risks.

The application includes a controlled demonstration of linkage-based attribute disclosure.

When an exact match is identified, the application uses the original `SourceRecordID` to retrieve associated service information from the existing database.

```mermaid
flowchart TD
    A["HMAC Token Comparison"]
    A --> B["Exact Match: 3/3"]
    B --> C["SourceRecordID"]
    C --> D["ClientServices"]
    D --> E["Services"]
    E --> F["Service Names and Rates"]
```

This experiment demonstrates that additional client information can be retrieved without reversing HMAC tokens or breaking AES-GCM encryption.

### Identified Privacy Risks

| Risk | Description |
|---|---|
| Identity Disclosure | Linking a pseudonymous record to an identifiable individual |
| Attribute Disclosure | Retrieving additional information associated with a matched individual |
| Linkability | Connecting records across different datasets |
| Equality Leakage | Observing repeated deterministic tokens |
| Key Compromise | Increased risk of candidate-identifier testing if the shared secret key is exposed |
| Insider Risk | Misuse of privileged access to original records or linked attributes |

The leakage demonstration is restricted to authorized administrators in the development environment. It illustrates potential privacy exposure rather than an actual authorization bypass.

## Security Considerations

The PPRL implementation is integrated into an existing application with multiple security mechanisms, including:

- AES-GCM encryption for selected sensitive database attributes
- HMAC-SHA256 for deterministic token generation
- Role-based access control
- ASP.NET Core Identity
- HTTPS/TLS
- Two-factor authentication
- Single sign-on
- Application secret management

The project emphasizes that cryptographic protection alone is insufficient to guarantee privacy. Database relationships, authorization policies, and information disclosure must also be considered.

## Performance and Scalability

The current implementation uses pairwise token comparison.

Given:

- N records in Organization A
- M records in Organization B
- Three composite tokens per record

The computational complexity is:

| Operation | Time Complexity |
|---|---|
| Token generation | O(N + M) |
| Pairwise record matching | O(N × M) |

The current approach is suitable for a small proof-of-concept dataset. Larger datasets would benefit from indexed token lookups, hash-based matching, blocking strategies, or database-level joins.

## Getting Started

### Prerequisites

- .NET 9 SDK
- Microsoft SQL Server
- Visual Studio or another compatible .NET development environment
- Entity Framework Core tools

### 1. Clone the Repository

```bash
git clone <repository-url>
cd <repository-directory>
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Configure the Database Connection

Configure the SQL Server connection string using the configuration settings required by the application.

Database credentials and other sensitive configuration values should not be committed to the repository.

### 4. Configure the HMAC Secret Key

Generate a cryptographically secure 32-byte secret key.

The following PowerShell commands generate a Base64-encoded key:

```powershell
$keyBytes = New-Object byte[] 32

$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($keyBytes)
$rng.Dispose()

$key = [Convert]::ToBase64String($keyBytes)

dotnet user-secrets init
dotnet user-secrets set "Pprl:SharedHmacKey" "$key"
```

Run these commands from the application project directory.

Both organizational datasets must use the same HMAC key to generate comparable tokens.

### 5. Initialize the Database

Configure the required application encryption settings and initialize the database using the project's existing migration or database setup procedure.

For an EF Core migration-based setup:

```bash
dotnet ef database update
```

Populate the database with synthetic client and partner records for testing.

### 6. Run the Application

```bash
dotnet run
```

Sign in using an appropriately configured administrator account and navigate to the PPRL page.

## Application Demonstration

The application supports the following experimental workflow:

1. Run PPRL to generate tokens and identify matching records.
2. Review exact and partial matching candidates.
3. Inspect the generated HMAC tokens in SQL Server.
4. Modify synthetic client information and regenerate tokens.
5. Evaluate changes in matching scores.
6. Run the controlled privacy leakage demonstration.
7. Analyze the relationship between record linkage and additional information disclosure.

## Current Limitations

- Both organizations are simulated within the same application and database.
- Deterministic token matching cannot directly handle spelling variations or typographical errors.
- All three composite identifiers depend on the date of birth.
- Retaining the original source record ID creates a potential re-identification path.
- Deterministic tokens may reveal equality patterns.
- The current pairwise matching approach has limited scalability.
- The experimental dataset is relatively small and synthetic.

## Future Improvements

- Separate organizational databases and security boundaries.
- Replace original source record IDs with independently generated random linkage identifiers.
- Maintain private identifier mapping tables within each organization.
- Implement indexed or hash-based matching to improve scalability.
- Investigate privacy-preserving fuzzy and probabilistic matching.
- Explore Private Set Intersection (PSI), Oblivious Pseudorandom Functions (OPRF), and Secure Multi-Party Computation (SMPC).
- Evaluate matching accuracy using larger synthetic datasets.
- Implement stricter disclosure policies and data minimization.
- Introduce key rotation and token version management.

## Key Takeaways

This project demonstrates how cryptographic techniques can support record linkage while reducing the direct exposure of personal identifiers.

It also highlights an important database security principle:

**Protecting personal identifiers does not automatically protect the information associated with those identifiers.**

Effective privacy-preserving systems require a combination of cryptography, secure database architecture, access control, and carefully designed information disclosure policies.

## References

Petersen, S. J., Lieberthal, R. D., Miller, K. J., & Vakil, N. H. (2023, January). *Privacy preserving record linkage (PPRL) strategy and recommendations: PPRL linkage strategies report* (Contract No. 75FCMC18D0047). The MITRE Corporation.

## Disclaimer

This project is an educational proof of concept developed for academic purposes. It uses synthetic test data and is not intended to serve as a production-ready privacy-preserving record linkage system.

The privacy leakage demonstration should only be performed in an authorized, controlled development environment.
