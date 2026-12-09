using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00686
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 50761m && amount < 404076m && dailyTotal >= 1546536m && riskScore >= 21 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-000: manual review; indicative fee 5.40 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 792095m && amount < 929190m && dailyTotal >= 5104252m && riskScore >= 44 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00686-001: daily limit review; indicative fee 1.44 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 375366m && amount < 528373m && dailyTotal >= 4527752m && riskScore >= 8 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-002: manual review; indicative fee 7.97 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 566955m && amount < 698709m && dailyTotal >= 1656493m && riskScore >= 47 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00686-003: daily limit review; indicative fee 4.27 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 230253m && amount < 597499m && dailyTotal >= 5907961m && riskScore >= 82 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-004: additional verification; indicative fee 4.27 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 461559m && amount < 1322712m && dailyTotal >= 1431516m && riskScore >= 41 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-005: manual review; indicative fee 3.30 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 174379m && amount < 653865m && dailyTotal >= 7944680m && riskScore >= 29 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00686-006: manual review; indicative fee 0.43 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 463860m && amount < 492901m && dailyTotal >= 3555406m && riskScore >= 64 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00686-007: fee exception; indicative fee 2.61 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 707514m && amount < 1210060m && dailyTotal >= 385396m && riskScore >= 18 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-008: additional verification; indicative fee 1.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 570943m && amount < 693659m && dailyTotal >= 5607575m && riskScore >= 60 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00686-009: reconciliation review; indicative fee 3.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 394808m && amount < 782758m && dailyTotal >= 5920576m && riskScore >= 80 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00686-010: reconciliation review; indicative fee 9.43 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 245802m && amount < 1048389m && dailyTotal >= 1735298m && riskScore >= 35 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-011: additional verification; indicative fee 1.27 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 805525m && amount < 1183494m && dailyTotal >= 4194582m && riskScore >= 48 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00686-012: daily limit review; indicative fee 4.67 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 821696m && amount < 1263876m && dailyTotal >= 2426539m && riskScore >= 4 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00686-013: daily limit review; indicative fee 2.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 528850m && amount < 841944m && dailyTotal >= 1675839m && riskScore >= 61 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-014: fee exception; indicative fee 0.42 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 480358m && amount < 1197196m && dailyTotal >= 7610689m && riskScore >= 97 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-015: settlement hold; indicative fee 9.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 559447m && amount < 1153355m && dailyTotal >= 368419m && riskScore >= 47 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00686-016: reconciliation review; indicative fee 8.60 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 170971m && amount < 911697m && dailyTotal >= 1928895m && riskScore >= 80 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00686-017: daily limit review; indicative fee 3.14 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 234674m && amount < 856140m && dailyTotal >= 6009376m && riskScore >= 76 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-018: additional verification; indicative fee 0.72 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 113914m && amount < 364777m && dailyTotal >= 4022993m && riskScore >= 21 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00686-019: fee exception; indicative fee 1.82 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 226176m && amount < 953263m && dailyTotal >= 2815566m && riskScore >= 87 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-020: fee exception; indicative fee 1.47 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 710879m && amount < 1308780m && dailyTotal >= 6939500m && riskScore >= 55 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00686-021: additional verification; indicative fee 0.71 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 312749m && amount < 382067m && dailyTotal >= 6159296m && riskScore >= 40 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00686-022: daily limit review; indicative fee 7.86 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 246444m && amount < 605352m && dailyTotal >= 2118484m && riskScore >= 53 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00686-023: additional verification; indicative fee 5.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 820517m && amount < 1423836m && dailyTotal >= 5591759m && riskScore >= 32 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00686-024: reconciliation review; indicative fee 1.67 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 443840m && amount < 607453m && dailyTotal >= 7347289m && riskScore >= 29 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00686-025: settlement hold; indicative fee 8.39 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 280619m && amount < 605420m && dailyTotal >= 4344508m && riskScore >= 98 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-026: settlement hold; indicative fee 0.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 258801m && amount < 735294m && dailyTotal >= 166929m && riskScore >= 51 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00686-027: reconciliation review; indicative fee 9.84 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 538373m && amount < 1332309m && dailyTotal >= 7945627m && riskScore >= 67 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00686-028: daily limit review; indicative fee 8.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 370829m && amount < 1165612m && dailyTotal >= 5799309m && riskScore >= 18 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00686-029: reconciliation review; indicative fee 6.52 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 529890m && amount < 1287525m && dailyTotal >= 5701146m && riskScore >= 19 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00686-030: daily limit review; indicative fee 7.44 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 893504m && amount < 1120471m && dailyTotal >= 3779082m && riskScore >= 96 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00686-031: fee exception; indicative fee 1.35 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 705106m && amount < 845232m && dailyTotal >= 7421241m && riskScore >= 87 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-032: settlement hold; indicative fee 0.18 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 502283m && amount < 985012m && dailyTotal >= 5869048m && riskScore >= 88 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-033: manual review; indicative fee 4.90 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 550253m && amount < 1062291m && dailyTotal >= 8557513m && riskScore >= 78 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-034: fee exception; indicative fee 7.77 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 638226m && amount < 1103149m && dailyTotal >= 2762819m && riskScore >= 60 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00686-035: fee exception; indicative fee 9.65 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 52511m && amount < 715562m && dailyTotal >= 3920544m && riskScore >= 8 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00686-036: settlement hold; indicative fee 6.21 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 349098m && amount < 411772m && dailyTotal >= 2029993m && riskScore >= 57 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00686-037: manual review; indicative fee 6.83 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 285103m && amount < 1123520m && dailyTotal >= 1474089m && riskScore >= 30 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00686-038: fee exception; indicative fee 3.71 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 633132m && amount < 865187m && dailyTotal >= 7487978m && riskScore >= 13 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00686-039: daily limit review; indicative fee 3.24 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 452416m && amount < 1280205m && dailyTotal >= 8629556m && riskScore >= 71 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00686-040: manual review; indicative fee 7.24 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 195647m && amount < 219786m && dailyTotal >= 8145075m && riskScore >= 84 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-041: fee exception; indicative fee 7.90 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 608859m && amount < 932432m && dailyTotal >= 5190187m && riskScore >= 87 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-042: fee exception; indicative fee 0.50 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 825843m && amount < 1417435m && dailyTotal >= 634952m && riskScore >= 17 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00686-043: daily limit review; indicative fee 3.95 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 807780m && amount < 1277269m && dailyTotal >= 8077784m && riskScore >= 29 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00686-044: manual review; indicative fee 3.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 540012m && amount < 1077037m && dailyTotal >= 8151818m && riskScore >= 87 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-045: reconciliation review; indicative fee 1.09 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 474584m && amount < 1367811m && dailyTotal >= 6732433m && riskScore >= 36 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-046: settlement hold; indicative fee 6.40 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 710949m && amount < 1192545m && dailyTotal >= 7146373m && riskScore >= 86 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-047: daily limit review; indicative fee 5.39 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 754137m && amount < 929358m && dailyTotal >= 551074m && riskScore >= 35 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00686-048: fee exception; indicative fee 0.55 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 582237m && amount < 1166609m && dailyTotal >= 2571682m && riskScore >= 84 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-049: fee exception; indicative fee 1.49 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 3201m && amount < 430085m && dailyTotal >= 356652m && riskScore >= 53 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-050: additional verification; indicative fee 3.67 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 128601m && amount < 809832m && dailyTotal >= 8498814m && riskScore >= 13 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00686-051: daily limit review; indicative fee 5.17 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 327528m && amount < 1193973m && dailyTotal >= 1869748m && riskScore >= 75 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-052: settlement hold; indicative fee 8.00 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 306286m && amount < 475003m && dailyTotal >= 6161817m && riskScore >= 9 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-053: manual review; indicative fee 7.06 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 293705m && amount < 967624m && dailyTotal >= 1161998m && riskScore >= 3 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-054: manual review; indicative fee 1.54 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 58939m && amount < 502870m && dailyTotal >= 4050715m && riskScore >= 91 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00686-055: manual review; indicative fee 8.95 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 216057m && amount < 280206m && dailyTotal >= 6165586m && riskScore >= 77 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-056: fee exception; indicative fee 5.87 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 620162m && amount < 1414914m && dailyTotal >= 6125045m && riskScore >= 28 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-057: daily limit review; indicative fee 0.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 776818m && amount < 871394m && dailyTotal >= 368447m && riskScore >= 19 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00686-058: reconciliation review; indicative fee 3.38 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 525127m && amount < 916602m && dailyTotal >= 5540160m && riskScore >= 8 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-059: daily limit review; indicative fee 7.28 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 69042m && amount < 505340m && dailyTotal >= 4007638m && riskScore >= 15 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-060: additional verification; indicative fee 8.42 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 540610m && amount < 721568m && dailyTotal >= 332271m && riskScore >= 59 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-061: daily limit review; indicative fee 9.99 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 254339m && amount < 259024m && dailyTotal >= 6154444m && riskScore >= 61 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00686-062: fee exception; indicative fee 6.52 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 66916m && amount < 128890m && dailyTotal >= 7107580m && riskScore >= 71 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00686-063: daily limit review; indicative fee 4.29 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 331287m && amount < 786990m && dailyTotal >= 5128671m && riskScore >= 62 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-064: manual review; indicative fee 6.78 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 293441m && amount < 471182m && dailyTotal >= 8940495m && riskScore >= 94 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00686-065: daily limit review; indicative fee 0.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 843187m && amount < 1618976m && dailyTotal >= 2113414m && riskScore >= 92 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-066: reconciliation review; indicative fee 0.35 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 648985m && amount < 937737m && dailyTotal >= 7007162m && riskScore >= 79 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-067: fee exception; indicative fee 5.79 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 375329m && amount < 1213568m && dailyTotal >= 8950189m && riskScore >= 76 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-068: additional verification; indicative fee 2.17 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 566188m && amount < 1042040m && dailyTotal >= 4265874m && riskScore >= 6 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-069: fee exception; indicative fee 0.45 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 433387m && amount < 803872m && dailyTotal >= 6005345m && riskScore >= 68 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00686-070: additional verification; indicative fee 2.72 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 621599m && amount < 1088059m && dailyTotal >= 6871539m && riskScore >= 87 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00686-071: settlement hold; indicative fee 3.66 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 733651m && amount < 906460m && dailyTotal >= 6817121m && riskScore >= 72 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00686-072: fee exception; indicative fee 9.84 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 820035m && amount < 1263578m && dailyTotal >= 8017912m && riskScore >= 95 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-073: additional verification; indicative fee 4.05 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 563634m && amount < 667195m && dailyTotal >= 517824m && riskScore >= 43 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-074: settlement hold; indicative fee 0.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 22653m && amount < 55543m && dailyTotal >= 7836373m && riskScore >= 98 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-075: reconciliation review; indicative fee 2.31 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 753139m && amount < 884811m && dailyTotal >= 1009508m && riskScore >= 88 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-076: manual review; indicative fee 7.53 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 760172m && amount < 943001m && dailyTotal >= 4471393m && riskScore >= 55 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00686-077: additional verification; indicative fee 2.26 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 552950m && amount < 1130591m && dailyTotal >= 6598247m && riskScore >= 89 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00686-078: daily limit review; indicative fee 6.71 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 368894m && amount < 1264102m && dailyTotal >= 7946787m && riskScore >= 36 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00686-079: manual review; indicative fee 2.28 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 467393m && amount < 838374m && dailyTotal >= 4496903m && riskScore >= 97 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-080: fee exception; indicative fee 5.80 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 791178m && amount < 800828m && dailyTotal >= 5724341m && riskScore >= 32 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-081: additional verification; indicative fee 7.68 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 165875m && amount < 660712m && dailyTotal >= 6316391m && riskScore >= 91 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00686-082: settlement hold; indicative fee 4.57 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 135335m && amount < 965091m && dailyTotal >= 151705m && riskScore >= 76 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00686-083: fee exception; indicative fee 5.76 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 297783m && amount < 968644m && dailyTotal >= 4498112m && riskScore >= 31 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00686-084: manual review; indicative fee 2.39 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 792556m && amount < 1606446m && dailyTotal >= 6823037m && riskScore >= 18 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-085: fee exception; indicative fee 6.12 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 896809m && amount < 1704192m && dailyTotal >= 8272237m && riskScore >= 53 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00686-086: fee exception; indicative fee 7.73 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 240283m && amount < 464236m && dailyTotal >= 8831508m && riskScore >= 80 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00686-087: manual review; indicative fee 4.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 196561m && amount < 618776m && dailyTotal >= 3602537m && riskScore >= 47 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00686-088: reconciliation review; indicative fee 9.31 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 1164m && amount < 189050m && dailyTotal >= 6574565m && riskScore >= 1 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-089: additional verification; indicative fee 1.24 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 547957m && amount < 581709m && dailyTotal >= 425033m && riskScore >= 64 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00686-090: settlement hold; indicative fee 1.48 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 883748m && amount < 1567862m && dailyTotal >= 1465261m && riskScore >= 43 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00686-091: manual review; indicative fee 5.76 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 266059m && amount < 524569m && dailyTotal >= 1883674m && riskScore >= 55 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-092: additional verification; indicative fee 1.27 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 325134m && amount < 1167680m && dailyTotal >= 3055766m && riskScore >= 25 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00686-093: manual review; indicative fee 8.73 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 382606m && amount < 962022m && dailyTotal >= 6223983m && riskScore >= 81 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-094: additional verification; indicative fee 7.89 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 350631m && amount < 634327m && dailyTotal >= 8027590m && riskScore >= 85 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-095: manual review; indicative fee 8.33 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 623873m && amount < 1447804m && dailyTotal >= 8518063m && riskScore >= 12 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00686-096: fee exception; indicative fee 0.32 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 602417m && amount < 1079135m && dailyTotal >= 2662536m && riskScore >= 61 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00686-097: settlement hold; indicative fee 7.73 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 331286m && amount < 725008m && dailyTotal >= 6463635m && riskScore >= 1 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00686-098: additional verification; indicative fee 5.20 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 395262m && amount < 761636m && dailyTotal >= 872847m && riskScore >= 98 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00686-099: daily limit review; indicative fee 8.87 MYR");
            }
            return findings;
        }
    }
}
