# Smart Router – Error Codes Documentation

This document describes the error codes used in the Smart Router application.

Each error code helps identify issues related to argument parsing, configuration, or application execution.

---

## Code_1 – Application Launch Error

**Meaning**  
An error occurred while attempting to launch the target application using the system process.

**Possible Causes**
- The executable path is incorrect or does not exist
- The `.exe` file is missing
- Insufficient execution permissions
- Missing dependencies or required libraries
- Invalid or malformed arguments
- Security software (antivirus/firewall) blocking execution

---

## Code_2 – Missing Argument

**Meaning**  
The application was launched without any arguments, or the argument is empty.

**Possible Causes**
- The URL or trigger was not correctly formatted
- No parameters were passed to the application

---

## Code_3 – Invalid Parameter Format

**Meaning**  
The received parameter is not a valid URL.

**Possible Causes**
- Incorrect URL format (missing scheme, malformed query, etc.)
- Incomplete or improperly encoded string

---

## Code_4 – Missing Topic

**Meaning**  
The required `TOPIC` parameter is not present in the URL.

**Possible Causes**
- The incoming request does not include a `TOPIC`
- The routing logic cannot determine which application to launch

---

## Code_5 – Unknown Topic

**Meaning**  
The provided `TOPIC` does not match any configured application.

**Possible Causes**
- Invalid or misspelled topic
- Missing configuration in the application settings

---

## Code_6 – Missing or Invalid Argument Value

**Meaning**  
One or more required arguments are missing or do not match the expected format.

**Possible Causes**
- Argument name mismatch between URL and configuration
- Required parameter not provided
- Incorrect argument naming convention

---

## Code_7 – Environment Mismatch

**Meaning**  
The source environment and the local application environment are not aligned.

**Possible Causes**
- Environment value in the URL differs from the local configuration
- Misconfiguration in application settings
- Incorrect environment mapping

---

## Notes

- All configurations are defined in `App.config`
- Topics and argument formats are dynamically resolved from configuration
- Logs are generated to help diagnose issues (trace, error, history)

---

## Best Practices

- Always validate the input URL before processing
- Ensure all required parameters are present
- Keep configuration files consistent across environments
- Use logging to trace and debug issues efficiently