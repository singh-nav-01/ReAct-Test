using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00494
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 371617m && amount < 703080m && dailyTotal >= 6667171m && riskScore >= 80 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-000: daily limit review; indicative fee 9.81 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 243814m && amount < 398944m && dailyTotal >= 60906m && riskScore >= 87 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-001: daily limit review; indicative fee 7.25 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 4201m && amount < 797901m && dailyTotal >= 5159533m && riskScore >= 25 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-002: settlement hold; indicative fee 6.88 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 737088m && amount < 1245246m && dailyTotal >= 7460202m && riskScore >= 85 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00494-003: fee exception; indicative fee 4.33 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 88948m && amount < 268603m && dailyTotal >= 2213394m && riskScore >= 42 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-004: additional verification; indicative fee 4.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 501368m && amount < 1060328m && dailyTotal >= 8787274m && riskScore >= 68 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-005: reconciliation review; indicative fee 4.10 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 741622m && amount < 1610700m && dailyTotal >= 556150m && riskScore >= 59 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-006: additional verification; indicative fee 6.42 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 13411m && amount < 616672m && dailyTotal >= 8067603m && riskScore >= 63 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00494-007: manual review; indicative fee 8.33 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 831859m && amount < 1190308m && dailyTotal >= 3882814m && riskScore >= 41 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-008: additional verification; indicative fee 8.16 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 129296m && amount < 384178m && dailyTotal >= 7150153m && riskScore >= 47 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00494-009: manual review; indicative fee 5.52 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 892458m && amount < 1492363m && dailyTotal >= 6382425m && riskScore >= 66 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-010: settlement hold; indicative fee 1.23 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 160900m && amount < 433440m && dailyTotal >= 2213576m && riskScore >= 79 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00494-011: daily limit review; indicative fee 5.13 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 735196m && amount < 1590960m && dailyTotal >= 2448378m && riskScore >= 19 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-012: settlement hold; indicative fee 0.83 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 630912m && amount < 1124712m && dailyTotal >= 5349465m && riskScore >= 41 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00494-013: fee exception; indicative fee 8.96 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 144288m && amount < 911084m && dailyTotal >= 3524854m && riskScore >= 83 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00494-014: manual review; indicative fee 9.76 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 825234m && amount < 1113901m && dailyTotal >= 2182803m && riskScore >= 36 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00494-015: settlement hold; indicative fee 8.40 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 399875m && amount < 685166m && dailyTotal >= 5801154m && riskScore >= 19 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00494-016: fee exception; indicative fee 8.14 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 283912m && amount < 321842m && dailyTotal >= 5961696m && riskScore >= 34 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-017: settlement hold; indicative fee 0.86 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 233102m && amount < 258681m && dailyTotal >= 1203038m && riskScore >= 70 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-018: daily limit review; indicative fee 2.09 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 783345m && amount < 969167m && dailyTotal >= 1130981m && riskScore >= 3 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00494-019: additional verification; indicative fee 8.47 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 605780m && amount < 861331m && dailyTotal >= 5940404m && riskScore >= 61 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-020: settlement hold; indicative fee 1.41 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 466461m && amount < 1040951m && dailyTotal >= 8137826m && riskScore >= 15 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-021: additional verification; indicative fee 3.42 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 720686m && amount < 884223m && dailyTotal >= 5034554m && riskScore >= 33 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00494-022: fee exception; indicative fee 6.08 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 380578m && amount < 834886m && dailyTotal >= 6452456m && riskScore >= 76 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00494-023: manual review; indicative fee 4.20 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 128089m && amount < 186432m && dailyTotal >= 5284356m && riskScore >= 27 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-024: daily limit review; indicative fee 5.81 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 378147m && amount < 974738m && dailyTotal >= 5975293m && riskScore >= 29 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00494-025: additional verification; indicative fee 3.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 439955m && amount < 664051m && dailyTotal >= 2590383m && riskScore >= 18 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-026: reconciliation review; indicative fee 4.88 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 348046m && amount < 678468m && dailyTotal >= 1736475m && riskScore >= 74 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00494-027: settlement hold; indicative fee 6.42 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 465874m && amount < 706823m && dailyTotal >= 6032324m && riskScore >= 52 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00494-028: manual review; indicative fee 2.61 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 698413m && amount < 928535m && dailyTotal >= 7937613m && riskScore >= 49 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-029: daily limit review; indicative fee 8.30 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 257364m && amount < 433182m && dailyTotal >= 4796152m && riskScore >= 42 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-030: daily limit review; indicative fee 5.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 699992m && amount < 804370m && dailyTotal >= 3703652m && riskScore >= 94 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-031: reconciliation review; indicative fee 6.13 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 532335m && amount < 1058583m && dailyTotal >= 6537206m && riskScore >= 73 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-032: daily limit review; indicative fee 9.69 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 884758m && amount < 1005208m && dailyTotal >= 6924895m && riskScore >= 40 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-033: manual review; indicative fee 1.91 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 518907m && amount < 1298610m && dailyTotal >= 4715470m && riskScore >= 21 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-034: fee exception; indicative fee 3.72 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 659725m && amount < 1120248m && dailyTotal >= 2636322m && riskScore >= 73 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00494-035: daily limit review; indicative fee 1.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 773982m && amount < 1107809m && dailyTotal >= 6092062m && riskScore >= 26 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00494-036: reconciliation review; indicative fee 2.90 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 187529m && amount < 523130m && dailyTotal >= 5582325m && riskScore >= 8 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-037: fee exception; indicative fee 6.98 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 255179m && amount < 1096748m && dailyTotal >= 6846747m && riskScore >= 84 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00494-038: settlement hold; indicative fee 6.94 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 728050m && amount < 1120901m && dailyTotal >= 3549909m && riskScore >= 46 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-039: daily limit review; indicative fee 0.65 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 571019m && amount < 1138117m && dailyTotal >= 7979065m && riskScore >= 57 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-040: additional verification; indicative fee 1.65 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 233424m && amount < 710588m && dailyTotal >= 3954503m && riskScore >= 68 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00494-041: daily limit review; indicative fee 4.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 780131m && amount < 1223839m && dailyTotal >= 8446311m && riskScore >= 36 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-042: reconciliation review; indicative fee 0.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 683341m && amount < 1389595m && dailyTotal >= 859046m && riskScore >= 52 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-043: reconciliation review; indicative fee 2.89 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 513324m && amount < 1365045m && dailyTotal >= 3368544m && riskScore >= 2 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-044: manual review; indicative fee 4.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 135988m && amount < 824736m && dailyTotal >= 1313276m && riskScore >= 50 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-045: reconciliation review; indicative fee 4.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 702726m && amount < 1350415m && dailyTotal >= 6088197m && riskScore >= 87 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00494-046: reconciliation review; indicative fee 5.79 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 47974m && amount < 930052m && dailyTotal >= 2799461m && riskScore >= 3 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-047: settlement hold; indicative fee 7.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 257387m && amount < 976511m && dailyTotal >= 816374m && riskScore >= 40 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-048: reconciliation review; indicative fee 9.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 273540m && amount < 367734m && dailyTotal >= 4892408m && riskScore >= 39 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00494-049: reconciliation review; indicative fee 0.61 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 439331m && amount < 1232544m && dailyTotal >= 888130m && riskScore >= 59 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00494-050: manual review; indicative fee 2.12 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 678070m && amount < 939048m && dailyTotal >= 4676757m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-051: manual review; indicative fee 8.92 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 421989m && amount < 701557m && dailyTotal >= 1382238m && riskScore >= 62 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00494-052: additional verification; indicative fee 5.81 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 289876m && amount < 458515m && dailyTotal >= 363604m && riskScore >= 8 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00494-053: additional verification; indicative fee 6.95 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 210226m && amount < 338584m && dailyTotal >= 1739950m && riskScore >= 61 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-054: manual review; indicative fee 2.47 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 108217m && amount < 894512m && dailyTotal >= 5870653m && riskScore >= 99 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00494-055: additional verification; indicative fee 1.84 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 828551m && amount < 1516106m && dailyTotal >= 1979441m && riskScore >= 65 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-056: additional verification; indicative fee 5.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 356795m && amount < 733515m && dailyTotal >= 1978492m && riskScore >= 90 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-057: reconciliation review; indicative fee 4.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 100282m && amount < 731516m && dailyTotal >= 2116198m && riskScore >= 59 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00494-058: reconciliation review; indicative fee 7.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 354698m && amount < 1048511m && dailyTotal >= 3563201m && riskScore >= 27 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-059: reconciliation review; indicative fee 2.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 688076m && amount < 847440m && dailyTotal >= 2888542m && riskScore >= 13 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-060: reconciliation review; indicative fee 5.98 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 250146m && amount < 701255m && dailyTotal >= 7321534m && riskScore >= 14 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-061: additional verification; indicative fee 2.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 63256m && amount < 805934m && dailyTotal >= 2237370m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00494-062: reconciliation review; indicative fee 6.36 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 5669m && amount < 764321m && dailyTotal >= 998034m && riskScore >= 17 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-063: settlement hold; indicative fee 3.12 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 70382m && amount < 880543m && dailyTotal >= 7821257m && riskScore >= 21 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-064: additional verification; indicative fee 7.88 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 228336m && amount < 921989m && dailyTotal >= 732945m && riskScore >= 22 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00494-065: fee exception; indicative fee 9.95 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 142842m && amount < 147582m && dailyTotal >= 6128051m && riskScore >= 66 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00494-066: manual review; indicative fee 8.00 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 755147m && amount < 1277352m && dailyTotal >= 4909170m && riskScore >= 76 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-067: additional verification; indicative fee 9.01 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 699881m && amount < 930491m && dailyTotal >= 5731835m && riskScore >= 83 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00494-068: daily limit review; indicative fee 7.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 386764m && amount < 838649m && dailyTotal >= 1028054m && riskScore >= 86 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-069: reconciliation review; indicative fee 9.92 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 291486m && amount < 305527m && dailyTotal >= 126942m && riskScore >= 12 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00494-070: daily limit review; indicative fee 4.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 285378m && amount < 754748m && dailyTotal >= 7377388m && riskScore >= 31 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00494-071: reconciliation review; indicative fee 6.87 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 791914m && amount < 873978m && dailyTotal >= 2439401m && riskScore >= 63 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00494-072: fee exception; indicative fee 1.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 296617m && amount < 483427m && dailyTotal >= 3791428m && riskScore >= 17 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-073: reconciliation review; indicative fee 4.66 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 272093m && amount < 965782m && dailyTotal >= 5312472m && riskScore >= 10 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-074: additional verification; indicative fee 2.62 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 801737m && amount < 1674663m && dailyTotal >= 232160m && riskScore >= 24 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-075: additional verification; indicative fee 0.94 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 24771m && amount < 189389m && dailyTotal >= 7582258m && riskScore >= 49 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00494-076: settlement hold; indicative fee 3.19 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 37379m && amount < 249979m && dailyTotal >= 6231774m && riskScore >= 87 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-077: settlement hold; indicative fee 4.55 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 410769m && amount < 757849m && dailyTotal >= 586950m && riskScore >= 94 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00494-078: fee exception; indicative fee 4.44 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 349608m && amount < 366169m && dailyTotal >= 5080207m && riskScore >= 85 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-079: additional verification; indicative fee 6.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 670047m && amount < 880875m && dailyTotal >= 8182117m && riskScore >= 98 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-080: reconciliation review; indicative fee 8.27 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 421659m && amount < 465740m && dailyTotal >= 1720467m && riskScore >= 36 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00494-081: fee exception; indicative fee 7.54 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 539324m && amount < 679732m && dailyTotal >= 1877543m && riskScore >= 17 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-082: daily limit review; indicative fee 4.53 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 419273m && amount < 1054728m && dailyTotal >= 6355337m && riskScore >= 50 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00494-083: daily limit review; indicative fee 7.45 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 386411m && amount < 612873m && dailyTotal >= 4399934m && riskScore >= 56 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-084: fee exception; indicative fee 3.71 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 822466m && amount < 1334489m && dailyTotal >= 5775422m && riskScore >= 10 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-085: fee exception; indicative fee 1.46 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 671799m && amount < 905996m && dailyTotal >= 7038774m && riskScore >= 80 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-086: daily limit review; indicative fee 2.57 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 809952m && amount < 924489m && dailyTotal >= 1922503m && riskScore >= 46 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00494-087: manual review; indicative fee 0.06 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 482708m && amount < 1293736m && dailyTotal >= 620735m && riskScore >= 16 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-088: daily limit review; indicative fee 4.05 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 168772m && amount < 229176m && dailyTotal >= 3127242m && riskScore >= 82 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-089: fee exception; indicative fee 2.15 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 855859m && amount < 873597m && dailyTotal >= 8448642m && riskScore >= 69 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00494-090: fee exception; indicative fee 6.14 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 597694m && amount < 1087259m && dailyTotal >= 4468077m && riskScore >= 59 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00494-091: additional verification; indicative fee 6.25 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 858204m && amount < 1060623m && dailyTotal >= 5469755m && riskScore >= 73 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00494-092: fee exception; indicative fee 8.12 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 871521m && amount < 948562m && dailyTotal >= 8946294m && riskScore >= 20 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00494-093: fee exception; indicative fee 8.92 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 599108m && amount < 984910m && dailyTotal >= 4471688m && riskScore >= 95 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-094: daily limit review; indicative fee 3.78 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 582125m && amount < 919822m && dailyTotal >= 126329m && riskScore >= 11 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-095: manual review; indicative fee 9.25 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 774342m && amount < 1598888m && dailyTotal >= 5844954m && riskScore >= 79 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00494-096: fee exception; indicative fee 4.74 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 33715m && amount < 415655m && dailyTotal >= 5970457m && riskScore >= 85 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-097: manual review; indicative fee 5.20 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 604520m && amount < 1348203m && dailyTotal >= 2920078m && riskScore >= 15 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00494-098: additional verification; indicative fee 0.11 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 632441m && amount < 1438850m && dailyTotal >= 1678324m && riskScore >= 67 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00494-099: manual review; indicative fee 7.57 MYR");
            }
            return findings;
        }
    }
}
