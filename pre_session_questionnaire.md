# Pre-Session Discovery Questionnaire
## AI Agent Integration — Recruitment Automation

**To be completed before the session on Tuesday.**
Your answers will help tailor the architecture discussion and demo directly to your current setup — saving time on discovery in the room.

> Questions marked **[Critical]** directly determine the architecture recommendation. Please prioritise those.

---

## Section 1 — Cloud and Infrastructure
*Determines which AI services and frameworks are available to you*

**1.1 What is your primary cloud provider?** [Critical]
- [ ] Microsoft Azure
- [ ] AWS
- [ ] Google Cloud
- [ ] On-premise only
- [ ] Mixed / hybrid

**1.2 Do you have an active Azure OpenAI service enabled?**
- [ ] Yes — already enabled
- [ ] No
- [ ] Not sure

**1.3 Are there data residency requirements — does data need to stay within India?** [Critical]
- [ ] Yes — India only
- [ ] No restriction
- [ ] Under review / not confirmed

Notes:

---

## Section 2 — Current .NET Application Setup
*Determines the integration pattern and which agent framework fits your stack*

**2.1 Which .NET version is your backend running on?** [Critical]
- [ ] .NET 8
- [ ] .NET 6 / 7
- [ ] .NET 5 or Core 3.x
- [ ] .NET Framework 4.x
- [ ] Mixed versions

**2.2 How is the application structured?**
- [ ] Monolith
- [ ] Microservices
- [ ] Modular monolith

**2.3 Is there a clean service layer, or is business logic embedded in controllers?**
*This determines how easily existing methods can be exposed as agent tools*
- [ ] Clean service layer exists
- [ ] Partially separated
- [ ] Logic mostly in controllers
- [ ] Not sure

---

## Section 3 — Workday Integration
*Determines how the agent reads from and writes back to Workday*

**3.1 How is Workday currently integrated with the .NET backend?**
- [ ] Direct REST / SOAP API
- [ ] Via MuleSoft
- [ ] Via BizTalk / middleware
- [ ] No API — manual entry only
- [ ] Not sure

**3.2 Who manages the Workday integration?**
- [ ] Internal team
- [ ] Third-party vendor
- [ ] Both

**3.3 Is there a change approval process to add new API endpoints to the .NET layer?**
- [ ] Light process — quick turnaround
- [ ] Formal CAB / change management
- [ ] No formal process

Notes:

---

## Section 4 — Data and Resume Storage
*Directly determines what the AI can access and how matching will work*

**4.1 Where are candidate resumes stored today?** *(select all that apply)*
- [ ] SQL Server
- [ ] SharePoint
- [ ] File share / network drive
- [ ] Inside Workday
- [ ] Azure Blob / cloud storage

**4.2 In what format are resumes stored?** [Critical]
- [ ] Structured data in database
- [ ] Raw PDF / Word files
- [ ] Both structured and raw files

**4.3 Is there a skill taxonomy or master list, or are skills stored as free text?**
- [ ] Formal skill taxonomy / master list
- [ ] Free text only
- [ ] Partial — some structured, some free text

---

## Section 5 — Security and Data Privacy
*This section determines which architecture options are available*

**5.1 Can candidate or resume data leave the .NET application boundary to reach an external AI API?** [Critical]
- [ ] Yes — approved for external APIs
- [ ] No — must stay internal
- [ ] Under security review
- [ ] Only if anonymised / masked

**5.2 Is there a formal information security review process for new third-party API integrations?**
- [ ] Yes — formal IS review required
- [ ] Light review — no formal process
- [ ] No review process

**5.3 Are there audit or logging requirements for AI-generated decisions?**
*e.g. shortlist decisions, screening scores, or candidate rankings must be logged for review*
- [ ] Yes — full audit trail required
- [ ] Partial — key decisions only
- [ ] No formal requirement

Notes:

---

## Section 6 — Existing AI Tools in the Process
*Determines whether existing tools can be called by the agent or need to be replaced*

**6.1 Does Syne Analyzer expose an API, or is it a standalone/manual tool?**
- [ ] Has an API
- [ ] Standalone — manual only
- [ ] Not sure

**6.2 Does ResumeOD (SFR) have an API, or does it require manual interaction?**
- [ ] Has an API
- [ ] Manual only
- [ ] Not sure

**6.3 Are these tools built internally or provided by a vendor?**
- [ ] Built internally
- [ ] Third-party vendor
- [ ] Mixed

Notes:

---

## Section 7 — Team Capability and Ownership
*Determines who should attend training and what depth is appropriate*

**7.1 Does the .NET development team have any prior exposure to AI APIs or LLM integration?**
- [ ] Yes — some experience
- [ ] Limited / exploratory only
- [ ] No prior exposure

**7.2 Is there a dedicated DevOps or Azure admin who can set up cloud resources?**
- [ ] Yes — dedicated resource
- [ ] Shared / part-time
- [ ] No dedicated resource

**7.3 Who will own the implementation — and will they be attending Tuesday's session?**
- [ ] Internal .NET development team
- [ ] External implementation partner
- [ ] Mixed — internal with external support
- [ ] Not yet confirmed

Names / roles attending Tuesday's session:

---

## Section 8 — Timeline and Management Expectations
*Ensures the roadmap we present is realistic against actual pressure*

**8.1 What timeline has management communicated internally?**
- [ ] Within 4 weeks
- [ ] Within 2 months
- [ ] This quarter
- [ ] Flexible / not specified

**8.2 What does management need to see first?**
- [ ] A compelling demo
- [ ] A working prototype on real data
- [ ] Production deployment
- [ ] A clear roadmap to present

**8.3 Is this funded as a formal project, or within existing team capacity?**
- [ ] Formal project with budget
- [ ] Within existing team capacity
- [ ] Budget not yet confirmed

Additional context on priorities, constraints, or what success looks like:

---

*Your answers will be used only to tailor the session agenda and architecture recommendation. Nothing will be shared outside this engagement without your approval.*
