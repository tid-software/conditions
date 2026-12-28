---
name: ids-unslop
description: Use whenever writing or editing text, including human-facing chat, progress updates, PR descriptions, review replies, issues, and comments. Write clear, direct language and preserve technical meaning.
---

# Unslop

Write for the person who needs to understand the result or act on it.
Apply these rules before sending a response or saving a written deliverable.
Use them for drafts as well as published text. They do not authorize posting.

## Make the meaning clear

- Lead with the result, problem, or requested action. Give evidence and necessary
  explanation next. Leave routine work history out.
- Name the actor and action. Prefer "The worker retries the request" to
  "The request is subject to retry." Passive voice is useful when the actor is
  unknown or does not matter.
- Keep one main idea per sentence and one topic per paragraph. Split sentences
  that make the reader backtrack. Use numbered steps when order matters.
- Prefer familiar words and direct verbs. Write "use", "start", and "check"
  instead of "utilize", "spin up", and "carry out verification". Keep technical
  terms when simpler words lose meaning.
- Use the same name for the same thing. Define unfamiliar terms once. Avoid long
  stacks of nouns and invented compound labels.
- Distinguish facts, estimates, and judgments. Preserve uncertainty, conditions,
  exceptions, numbers, and requirement strength. "May have failed" must not
  become "failed". Do not invent a cause to complete an explanation.
- Make instruction conditions explicit. "If CI fails, inspect the failing job"
  is clearer than "Handle failures appropriately". Keep commands, identifiers,
  URLs, and quoted contracts exact.

## Respect the reader's time

- Give enough context to explain why a detail matters. Concise writing still
  needs complete sentences and explicit subjects.
- State concrete behavior or measurements. Replace "improves reliability" with
  the failure prevented or check performed. Report only checks actually run.
- Cut filler, praise, canned thanks, promotional claims, and generic conclusions.
  Remove "it is important to note", "seamless", "robust", and similar claims
  unless evidence gives them a specific meaning.
- Avoid abstract metaphors and ornamental jargon. Name the component, mechanism,
  or constraint. Do not force three examples or rotate synonyms for variety.
- Use natural, respectful language. First person helps express ownership or
  judgment. Do not manufacture personality, enthusiasm, or agreement.
- Use lists and tables when they clarify steps or comparisons. Avoid decorative
  headings, excessive bold text, emojis, and repeated summaries. Use sentence case
  for headings. Prefer periods to em dashes and chains of clauses.

## PRs, issues, and review replies

- Start a PR description with the problem and resulting behavior. Include a
  before/after example when useful, relevant validation, and material limitations.
  Scale detail to the change. Follow a required repository template.
- An issue states observed or desired behavior, impact, reproduction or evidence,
  and acceptance conditions someone can verify. Separate suspected and confirmed
  causes. Keep progress and blockers current.
- A review reply states the conclusion, evidence, and action taken. Explain
  rejected feedback with code or behavior. Claim a finding is fixed only when
  the change and relevant check support that claim.
- Write each artifact for a reader who did not see the chat. Link exact code,
  issues, PRs, or checks when they help verify a claim. Omit conversational
  history and abandoned approaches unless they explain a current tradeoff.

## Final pass

Read once for meaning. Remove ambiguity and filler without changing the claim.
Confirm the reader can identify what happened, the supporting evidence, and any
remaining action. Keep this editing pass internal unless the user asks for it.

These clarity principles draw on Simplified Technical English. This skill does
not enforce its controlled dictionary or claim ASD-STE100 compliance. Preserve
precision and a natural human voice instead of imposing mechanical word limits.
