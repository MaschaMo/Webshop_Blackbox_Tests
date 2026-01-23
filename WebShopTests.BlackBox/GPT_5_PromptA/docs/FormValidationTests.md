# FormValidationTests

- User Story: As a user, I want clear feedback when I enter invalid credentials or miss required fields so I can correct mistakes quickly.
- Preconditions: Login/Registration modal is available from the homepage. Form fields support standard validation.
- Test Steps:
  1. Open login modal.
  2. Enter an invalid email and a password, then submit.
  3. Verify a visible error message for invalid email.
  4. Switch to registration; submit with missing required fields.
  5. Verify required-field validation messages are shown.
- Expected Results: Error messages appear for invalid email and missing required inputs; modal remains interactive.
- Usability Criterion: Error Tolerance (prevention & recovery), Consistency (messages and placement), Satisfaction (clear feedback).
- Metrics: Time-to-error-display after submit (ms); counts of validation messages.

## Visualizations
- Interaction Flow: Home → Login → Submit invalid → Error → Register → Submit empty → Validation
- Screenshot Documentation: login_modal_open, login_invalid_email_attempt, registration_form_open, registration_required_field_errors
