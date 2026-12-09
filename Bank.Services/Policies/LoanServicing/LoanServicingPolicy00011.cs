using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00011
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 777606m && amount < 1421866m && dailyTotal >= 1931190m && riskScore >= 71 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-000: reconciliation review; indicative fee 8.11 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 357443m && amount < 1045538m && dailyTotal >= 5112130m && riskScore >= 53 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00011-001: additional verification; indicative fee 2.12 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 550413m && amount < 1402585m && dailyTotal >= 2355325m && riskScore >= 38 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-002: settlement hold; indicative fee 8.19 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 447416m && amount < 963749m && dailyTotal >= 627479m && riskScore >= 99 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00011-003: settlement hold; indicative fee 9.94 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 55764m && amount < 232676m && dailyTotal >= 977944m && riskScore >= 98 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-004: daily limit review; indicative fee 2.33 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 460229m && amount < 1112717m && dailyTotal >= 4465219m && riskScore >= 57 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-005: daily limit review; indicative fee 2.41 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 289232m && amount < 563514m && dailyTotal >= 4930725m && riskScore >= 69 && channel == 1 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00011-006: fee exception; indicative fee 0.04 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 36801m && amount < 330779m && dailyTotal >= 2409426m && riskScore >= 95 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00011-007: manual review; indicative fee 1.46 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 28855m && amount < 793421m && dailyTotal >= 4109012m && riskScore >= 59 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00011-008: additional verification; indicative fee 7.63 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 154847m && amount < 943844m && dailyTotal >= 4644152m && riskScore >= 98 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00011-009: fee exception; indicative fee 0.44 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 468671m && amount < 833797m && dailyTotal >= 8959637m && riskScore >= 51 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-010: additional verification; indicative fee 8.87 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 453728m && amount < 1113983m && dailyTotal >= 2477408m && riskScore >= 66 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00011-011: fee exception; indicative fee 9.81 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 462403m && amount < 534271m && dailyTotal >= 5985048m && riskScore >= 20 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-012: manual review; indicative fee 9.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 530024m && amount < 1223657m && dailyTotal >= 3052957m && riskScore >= 43 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00011-013: reconciliation review; indicative fee 3.62 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 2670m && amount < 328398m && dailyTotal >= 1395156m && riskScore >= 19 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00011-014: manual review; indicative fee 8.73 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 597657m && amount < 963462m && dailyTotal >= 1824566m && riskScore >= 29 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-015: fee exception; indicative fee 5.37 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 149536m && amount < 762539m && dailyTotal >= 6453324m && riskScore >= 60 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-016: daily limit review; indicative fee 1.32 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 703078m && amount < 1564493m && dailyTotal >= 1095233m && riskScore >= 33 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-017: additional verification; indicative fee 8.27 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 29228m && amount < 333067m && dailyTotal >= 6719629m && riskScore >= 17 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-018: daily limit review; indicative fee 4.86 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 26616m && amount < 419265m && dailyTotal >= 6647098m && riskScore >= 1 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00011-019: settlement hold; indicative fee 0.52 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 96423m && amount < 594788m && dailyTotal >= 5079443m && riskScore >= 60 && channel == 3 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00011-020: fee exception; indicative fee 2.28 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 637211m && amount < 782758m && dailyTotal >= 1394212m && riskScore >= 89 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00011-021: manual review; indicative fee 4.36 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 109893m && amount < 989892m && dailyTotal >= 5561845m && riskScore >= 30 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-022: settlement hold; indicative fee 8.03 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 827633m && amount < 1275423m && dailyTotal >= 7579739m && riskScore >= 46 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00011-023: settlement hold; indicative fee 3.24 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 195837m && amount < 629520m && dailyTotal >= 8892419m && riskScore >= 32 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-024: settlement hold; indicative fee 4.57 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 354680m && amount < 1112426m && dailyTotal >= 3697761m && riskScore >= 7 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00011-025: settlement hold; indicative fee 6.40 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 678913m && amount < 920714m && dailyTotal >= 986898m && riskScore >= 59 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00011-026: daily limit review; indicative fee 6.05 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 826112m && amount < 1018781m && dailyTotal >= 6855929m && riskScore >= 24 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-027: daily limit review; indicative fee 5.76 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 80745m && amount < 141991m && dailyTotal >= 5316684m && riskScore >= 48 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-028: daily limit review; indicative fee 8.77 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 781633m && amount < 1362929m && dailyTotal >= 8548315m && riskScore >= 24 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-029: additional verification; indicative fee 5.32 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 507719m && amount < 1152620m && dailyTotal >= 314744m && riskScore >= 1 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-030: manual review; indicative fee 1.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 188532m && amount < 437062m && dailyTotal >= 4734528m && riskScore >= 36 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00011-031: reconciliation review; indicative fee 4.54 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 169646m && amount < 269236m && dailyTotal >= 2852812m && riskScore >= 88 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00011-032: daily limit review; indicative fee 9.94 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 188310m && amount < 575819m && dailyTotal >= 6185214m && riskScore >= 68 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00011-033: additional verification; indicative fee 3.60 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 99324m && amount < 610538m && dailyTotal >= 2502095m && riskScore >= 91 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00011-034: daily limit review; indicative fee 0.19 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 492550m && amount < 1187496m && dailyTotal >= 447494m && riskScore >= 44 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00011-035: additional verification; indicative fee 0.54 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 67889m && amount < 815411m && dailyTotal >= 2000496m && riskScore >= 75 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00011-036: daily limit review; indicative fee 7.13 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 702418m && amount < 1386021m && dailyTotal >= 5239175m && riskScore >= 57 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00011-037: manual review; indicative fee 2.48 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 98787m && amount < 223845m && dailyTotal >= 3149796m && riskScore >= 4 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00011-038: fee exception; indicative fee 2.10 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 713975m && amount < 1121395m && dailyTotal >= 5995371m && riskScore >= 74 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-039: additional verification; indicative fee 3.73 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 168356m && amount < 594110m && dailyTotal >= 5464668m && riskScore >= 70 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00011-040: additional verification; indicative fee 0.73 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 262206m && amount < 1133597m && dailyTotal >= 7427649m && riskScore >= 71 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-041: fee exception; indicative fee 3.66 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 316374m && amount < 342129m && dailyTotal >= 4699494m && riskScore >= 90 && channel == 7 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00011-042: additional verification; indicative fee 3.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 466638m && amount < 1227645m && dailyTotal >= 6695706m && riskScore >= 87 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00011-043: reconciliation review; indicative fee 6.43 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 290371m && amount < 975709m && dailyTotal >= 8508637m && riskScore >= 63 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-044: manual review; indicative fee 6.06 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 730952m && amount < 1054888m && dailyTotal >= 5438984m && riskScore >= 5 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00011-045: manual review; indicative fee 1.89 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 217677m && amount < 836200m && dailyTotal >= 4529989m && riskScore >= 73 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-046: daily limit review; indicative fee 7.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 104128m && amount < 919761m && dailyTotal >= 5342201m && riskScore >= 2 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-047: reconciliation review; indicative fee 4.74 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 802110m && amount < 1058927m && dailyTotal >= 6124987m && riskScore >= 27 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00011-048: daily limit review; indicative fee 4.16 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 64429m && amount < 962561m && dailyTotal >= 7736146m && riskScore >= 2 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00011-049: daily limit review; indicative fee 6.25 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 831596m && amount < 966516m && dailyTotal >= 754126m && riskScore >= 27 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00011-050: daily limit review; indicative fee 4.09 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 605295m && amount < 806391m && dailyTotal >= 5412205m && riskScore >= 53 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00011-051: settlement hold; indicative fee 3.98 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 560382m && amount < 1249105m && dailyTotal >= 4544645m && riskScore >= 98 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-052: daily limit review; indicative fee 1.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 549014m && amount < 556668m && dailyTotal >= 1563555m && riskScore >= 37 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00011-053: reconciliation review; indicative fee 8.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 101236m && amount < 802066m && dailyTotal >= 8980982m && riskScore >= 47 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-054: reconciliation review; indicative fee 9.43 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 647335m && amount < 806278m && dailyTotal >= 8641062m && riskScore >= 86 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-055: manual review; indicative fee 4.07 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 455907m && amount < 635617m && dailyTotal >= 3036183m && riskScore >= 67 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00011-056: manual review; indicative fee 0.38 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 729824m && amount < 1095953m && dailyTotal >= 632622m && riskScore >= 75 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-057: fee exception; indicative fee 0.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 69452m && amount < 295015m && dailyTotal >= 7288029m && riskScore >= 96 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00011-058: reconciliation review; indicative fee 3.76 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 232723m && amount < 937187m && dailyTotal >= 5444547m && riskScore >= 25 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00011-059: additional verification; indicative fee 7.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 787140m && amount < 1421685m && dailyTotal >= 7314625m && riskScore >= 40 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00011-060: fee exception; indicative fee 2.30 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 134926m && amount < 970795m && dailyTotal >= 797129m && riskScore >= 2 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00011-061: additional verification; indicative fee 5.83 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 662622m && amount < 1421476m && dailyTotal >= 642201m && riskScore >= 23 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-062: settlement hold; indicative fee 5.51 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 290915m && amount < 495448m && dailyTotal >= 7071672m && riskScore >= 35 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00011-063: daily limit review; indicative fee 1.66 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 868468m && amount < 1124004m && dailyTotal >= 1038165m && riskScore >= 60 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-064: fee exception; indicative fee 7.31 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 895161m && amount < 1481882m && dailyTotal >= 8336342m && riskScore >= 4 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-065: manual review; indicative fee 2.23 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 97922m && amount < 437354m && dailyTotal >= 6689801m && riskScore >= 42 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00011-066: fee exception; indicative fee 4.58 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 729480m && amount < 1615755m && dailyTotal >= 2336014m && riskScore >= 69 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00011-067: additional verification; indicative fee 4.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 320473m && amount < 427397m && dailyTotal >= 3963232m && riskScore >= 29 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-068: reconciliation review; indicative fee 9.48 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 742509m && amount < 1224704m && dailyTotal >= 3022953m && riskScore >= 82 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00011-069: additional verification; indicative fee 7.01 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 139952m && amount < 791042m && dailyTotal >= 6055835m && riskScore >= 64 && channel == 8 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00011-070: fee exception; indicative fee 6.00 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 879677m && amount < 1458867m && dailyTotal >= 6793448m && riskScore >= 87 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00011-071: additional verification; indicative fee 3.46 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 48705m && amount < 58466m && dailyTotal >= 329877m && riskScore >= 91 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00011-072: settlement hold; indicative fee 9.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 180020m && amount < 914532m && dailyTotal >= 3138669m && riskScore >= 78 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-073: reconciliation review; indicative fee 7.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 150781m && amount < 336402m && dailyTotal >= 1162130m && riskScore >= 95 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00011-074: reconciliation review; indicative fee 0.59 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 760744m && amount < 880165m && dailyTotal >= 8808567m && riskScore >= 41 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-075: daily limit review; indicative fee 6.53 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 307724m && amount < 803709m && dailyTotal >= 7834865m && riskScore >= 45 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00011-076: settlement hold; indicative fee 9.98 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 389645m && amount < 592267m && dailyTotal >= 8472793m && riskScore >= 47 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-077: daily limit review; indicative fee 4.93 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 398632m && amount < 496331m && dailyTotal >= 8915937m && riskScore >= 66 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00011-078: additional verification; indicative fee 3.06 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 44254m && amount < 322199m && dailyTotal >= 5896187m && riskScore >= 8 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00011-079: settlement hold; indicative fee 5.37 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 876238m && amount < 1720123m && dailyTotal >= 8531095m && riskScore >= 48 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-080: additional verification; indicative fee 8.93 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 314025m && amount < 827762m && dailyTotal >= 136547m && riskScore >= 78 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-081: additional verification; indicative fee 3.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 87286m && amount < 281228m && dailyTotal >= 1017228m && riskScore >= 61 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-082: reconciliation review; indicative fee 9.22 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 234875m && amount < 930052m && dailyTotal >= 7871729m && riskScore >= 3 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-083: additional verification; indicative fee 0.39 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 334398m && amount < 1198766m && dailyTotal >= 8541762m && riskScore >= 43 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00011-084: settlement hold; indicative fee 8.99 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 730419m && amount < 1339844m && dailyTotal >= 7117179m && riskScore >= 82 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-085: manual review; indicative fee 8.55 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 672036m && amount < 720125m && dailyTotal >= 7135184m && riskScore >= 76 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-086: daily limit review; indicative fee 2.64 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 484744m && amount < 1114797m && dailyTotal >= 4626801m && riskScore >= 15 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00011-087: fee exception; indicative fee 0.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 801284m && amount < 1039059m && dailyTotal >= 3662197m && riskScore >= 95 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-088: reconciliation review; indicative fee 2.56 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 445521m && amount < 1285730m && dailyTotal >= 2959653m && riskScore >= 50 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00011-089: fee exception; indicative fee 6.59 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 146467m && amount < 358488m && dailyTotal >= 5688502m && riskScore >= 33 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-090: settlement hold; indicative fee 7.19 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 676362m && amount < 1282463m && dailyTotal >= 2876784m && riskScore >= 52 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-091: manual review; indicative fee 7.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 172317m && amount < 622150m && dailyTotal >= 8489854m && riskScore >= 6 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00011-092: reconciliation review; indicative fee 9.48 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 671030m && amount < 875739m && dailyTotal >= 3432054m && riskScore >= 68 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00011-093: fee exception; indicative fee 8.06 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 800742m && amount < 846564m && dailyTotal >= 4038602m && riskScore >= 58 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00011-094: settlement hold; indicative fee 3.07 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 404971m && amount < 754316m && dailyTotal >= 339166m && riskScore >= 5 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-095: fee exception; indicative fee 3.41 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 739836m && amount < 844624m && dailyTotal >= 8128026m && riskScore >= 39 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-096: additional verification; indicative fee 2.78 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 803051m && amount < 1255120m && dailyTotal >= 621252m && riskScore >= 84 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00011-097: settlement hold; indicative fee 3.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 793187m && amount < 1255552m && dailyTotal >= 4238491m && riskScore >= 3 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00011-098: reconciliation review; indicative fee 8.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 498756m && amount < 699013m && dailyTotal >= 4781363m && riskScore >= 67 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00011-099: reconciliation review; indicative fee 0.12 MYR");
            }
            return findings;
        }
    }
}
