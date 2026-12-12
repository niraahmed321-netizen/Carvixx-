using System.Collections.Generic;

namespace Carvixx.Managers
{
    // The car check (Part 2): ten symptoms and the services each one points to.
    // The rules are fixed in code, so the same answers always suggest the same services.
    public class DiagnosisManager
    {
        // One symptom and the service names it suggests.
        public class SymptomRule
        {
            public SymptomRule(string question, params string[] services)
            {
                Question = question;
                Services = services;
            }

            public string Question { get; }

            public string[] Services { get; }
        }

        public List<SymptomRule> Symptoms { get; } = new List<SymptomRule>
        {
            new SymptomRule("Is a warning light on (check engine, ABS or battery)?",
                            "Computer Diagnostics (OBD Scan)"),
            new SymptomRule("Does the engine knock, lose power or run rough?",
                            "Mechanical Repair", "Computer Diagnostics (OBD Scan)"),
            new SymptomRule("Do the brakes squeal, vibrate or feel soft?",
                            "Brake Services"),
            new SymptomRule("Does the car pull to one side or clunk over bumps?",
                            "Suspension Repair"),
            new SymptomRule("Is there a clicking noise when you turn the wheel?",
                            "CV Joints (Koblan) Repair"),
            new SymptomRule("Is the AC weak or not cold?",
                            "AC Recharge", "AC Repair"),
            new SymptomRule("Does the engine overheat or leak coolant?",
                            "Radiator Repair", "Cooling System Service"),
            new SymptomRule("Is it hard to start, or do the lights and windows fail?",
                            "Electrical Repair"),
            new SymptomRule("Do the gears slip or shift roughly?",
                            "Transmission Repair"),
            new SymptomRule("Was the last oil change more than 6 months or 10,000 km ago?",
                            "Oil Change")
        };

        public int Count
        {
            get { return Symptoms.Count; }
        }

        // Returns the service names suggested by the ticked symptoms, without duplicates.
        public List<string> Suggest(IEnumerable<int> tickedIndexes)
        {
            List<string> services = new List<string>();

            if (tickedIndexes == null) return services;

            foreach (int index in tickedIndexes)
            {
                if (index < 0 || index >= Symptoms.Count) continue;

                foreach (string service in Symptoms[index].Services)
                    if (!services.Contains(service))
                        services.Add(service);
            }

            return services;
        }
    }
}
