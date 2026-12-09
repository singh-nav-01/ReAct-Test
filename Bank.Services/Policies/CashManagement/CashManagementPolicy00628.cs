using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00628
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 822803m && amount < 1058536m && dailyTotal >= 2760919m && riskScore >= 89 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-000: daily limit review; indicative fee 0.11 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 777819m && amount < 1204153m && dailyTotal >= 7053011m && riskScore >= 75 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00628-001: daily limit review; indicative fee 7.48 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 552662m && amount < 1306895m && dailyTotal >= 6479487m && riskScore >= 16 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00628-002: daily limit review; indicative fee 0.72 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 296781m && amount < 1097954m && dailyTotal >= 3633305m && riskScore >= 18 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00628-003: additional verification; indicative fee 7.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 125515m && amount < 214556m && dailyTotal >= 3019027m && riskScore >= 97 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-004: reconciliation review; indicative fee 0.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 23389m && amount < 817066m && dailyTotal >= 878883m && riskScore >= 52 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-005: reconciliation review; indicative fee 4.18 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 397550m && amount < 1058646m && dailyTotal >= 1447565m && riskScore >= 4 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-006: manual review; indicative fee 0.01 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 359352m && amount < 400907m && dailyTotal >= 8078638m && riskScore >= 26 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-007: fee exception; indicative fee 4.50 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 148071m && amount < 157651m && dailyTotal >= 6666874m && riskScore >= 65 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-008: daily limit review; indicative fee 9.18 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 768220m && amount < 920045m && dailyTotal >= 1672135m && riskScore >= 89 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00628-009: fee exception; indicative fee 4.82 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 311135m && amount < 1062260m && dailyTotal >= 2348749m && riskScore >= 71 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-010: fee exception; indicative fee 7.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 577998m && amount < 1284069m && dailyTotal >= 6669712m && riskScore >= 87 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-011: reconciliation review; indicative fee 3.92 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 508604m && amount < 1048135m && dailyTotal >= 7652562m && riskScore >= 85 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-012: manual review; indicative fee 2.88 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 715920m && amount < 1175434m && dailyTotal >= 1151668m && riskScore >= 18 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-013: daily limit review; indicative fee 6.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 811140m && amount < 1505249m && dailyTotal >= 2223839m && riskScore >= 10 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-014: reconciliation review; indicative fee 4.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 682978m && amount < 1029243m && dailyTotal >= 6606200m && riskScore >= 73 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-015: reconciliation review; indicative fee 7.94 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 714737m && amount < 866907m && dailyTotal >= 2978724m && riskScore >= 12 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-016: additional verification; indicative fee 6.02 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 584969m && amount < 1413002m && dailyTotal >= 7924226m && riskScore >= 11 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-017: fee exception; indicative fee 8.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 817077m && amount < 1514043m && dailyTotal >= 1129858m && riskScore >= 26 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-018: reconciliation review; indicative fee 1.59 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 741136m && amount < 1271115m && dailyTotal >= 2758155m && riskScore >= 73 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-019: settlement hold; indicative fee 6.50 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 779445m && amount < 1315684m && dailyTotal >= 7123486m && riskScore >= 51 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-020: manual review; indicative fee 7.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 315163m && amount < 1189763m && dailyTotal >= 5394728m && riskScore >= 12 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-021: reconciliation review; indicative fee 3.04 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 378701m && amount < 1106622m && dailyTotal >= 7669071m && riskScore >= 69 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00628-022: fee exception; indicative fee 8.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 376903m && amount < 614090m && dailyTotal >= 2371029m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00628-023: reconciliation review; indicative fee 5.96 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 196892m && amount < 634651m && dailyTotal >= 6233983m && riskScore >= 68 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-024: daily limit review; indicative fee 7.17 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 859310m && amount < 1155661m && dailyTotal >= 5334774m && riskScore >= 64 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00628-025: manual review; indicative fee 1.67 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 492657m && amount < 1189849m && dailyTotal >= 3097586m && riskScore >= 69 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-026: additional verification; indicative fee 5.86 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 272224m && amount < 569863m && dailyTotal >= 3789126m && riskScore >= 42 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00628-027: daily limit review; indicative fee 0.71 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 322141m && amount < 1072631m && dailyTotal >= 8876838m && riskScore >= 31 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-028: settlement hold; indicative fee 0.60 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 756878m && amount < 1072743m && dailyTotal >= 3384475m && riskScore >= 18 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-029: settlement hold; indicative fee 5.63 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 48286m && amount < 673210m && dailyTotal >= 937474m && riskScore >= 93 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-030: daily limit review; indicative fee 8.46 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 817344m && amount < 1673007m && dailyTotal >= 8015913m && riskScore >= 49 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00628-031: additional verification; indicative fee 8.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 549239m && amount < 1323145m && dailyTotal >= 6421156m && riskScore >= 65 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-032: reconciliation review; indicative fee 6.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 208752m && amount < 589891m && dailyTotal >= 1746440m && riskScore >= 78 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-033: reconciliation review; indicative fee 4.54 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 450987m && amount < 1082334m && dailyTotal >= 5190876m && riskScore >= 1 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00628-034: manual review; indicative fee 6.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 263144m && amount < 869651m && dailyTotal >= 7265159m && riskScore >= 65 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-035: reconciliation review; indicative fee 8.73 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 351385m && amount < 466082m && dailyTotal >= 3800317m && riskScore >= 8 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-036: additional verification; indicative fee 6.71 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 41111m && amount < 767364m && dailyTotal >= 1916570m && riskScore >= 79 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00628-037: manual review; indicative fee 2.07 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 689231m && amount < 1144762m && dailyTotal >= 7217384m && riskScore >= 58 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-038: daily limit review; indicative fee 8.45 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 43582m && amount < 772162m && dailyTotal >= 7103284m && riskScore >= 31 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-039: manual review; indicative fee 6.91 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 93944m && amount < 672851m && dailyTotal >= 8811648m && riskScore >= 18 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-040: additional verification; indicative fee 1.40 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 23126m && amount < 173410m && dailyTotal >= 3420286m && riskScore >= 73 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-041: daily limit review; indicative fee 1.02 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 616277m && amount < 1076330m && dailyTotal >= 392964m && riskScore >= 57 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00628-042: manual review; indicative fee 3.55 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 310833m && amount < 349239m && dailyTotal >= 7348884m && riskScore >= 52 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-043: daily limit review; indicative fee 4.45 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 631892m && amount < 864122m && dailyTotal >= 8746789m && riskScore >= 72 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00628-044: manual review; indicative fee 3.39 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 886072m && amount < 1090607m && dailyTotal >= 8459219m && riskScore >= 66 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-045: fee exception; indicative fee 1.42 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 267460m && amount < 374527m && dailyTotal >= 4870801m && riskScore >= 22 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-046: manual review; indicative fee 5.56 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 294000m && amount < 541879m && dailyTotal >= 8552454m && riskScore >= 32 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-047: daily limit review; indicative fee 7.91 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 67914m && amount < 148279m && dailyTotal >= 8855208m && riskScore >= 57 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-048: additional verification; indicative fee 1.90 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 584296m && amount < 1068048m && dailyTotal >= 7361537m && riskScore >= 62 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-049: additional verification; indicative fee 4.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 632157m && amount < 1521999m && dailyTotal >= 7451408m && riskScore >= 82 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-050: reconciliation review; indicative fee 5.20 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 365295m && amount < 858519m && dailyTotal >= 2812006m && riskScore >= 88 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-051: fee exception; indicative fee 6.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 716235m && amount < 1025042m && dailyTotal >= 2442214m && riskScore >= 91 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-052: reconciliation review; indicative fee 7.30 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 414708m && amount < 1251850m && dailyTotal >= 6572102m && riskScore >= 87 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00628-053: daily limit review; indicative fee 8.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 201265m && amount < 950017m && dailyTotal >= 2434794m && riskScore >= 89 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00628-054: reconciliation review; indicative fee 9.60 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 345304m && amount < 373279m && dailyTotal >= 1392276m && riskScore >= 40 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-055: daily limit review; indicative fee 5.04 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 341316m && amount < 1172705m && dailyTotal >= 3609630m && riskScore >= 67 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00628-056: manual review; indicative fee 2.10 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 451025m && amount < 792425m && dailyTotal >= 5942907m && riskScore >= 29 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-057: fee exception; indicative fee 9.54 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 592249m && amount < 1286062m && dailyTotal >= 7949211m && riskScore >= 17 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-058: settlement hold; indicative fee 9.84 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 463520m && amount < 845752m && dailyTotal >= 7846312m && riskScore >= 27 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-059: fee exception; indicative fee 8.86 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 709846m && amount < 1449974m && dailyTotal >= 8682717m && riskScore >= 12 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-060: fee exception; indicative fee 1.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 666880m && amount < 1179596m && dailyTotal >= 2397625m && riskScore >= 16 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00628-061: reconciliation review; indicative fee 2.11 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 541805m && amount < 1426303m && dailyTotal >= 767268m && riskScore >= 8 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-062: manual review; indicative fee 8.97 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 212157m && amount < 1093229m && dailyTotal >= 7648881m && riskScore >= 80 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-063: fee exception; indicative fee 2.78 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 752256m && amount < 840850m && dailyTotal >= 1980221m && riskScore >= 1 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-064: additional verification; indicative fee 1.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 378474m && amount < 1146370m && dailyTotal >= 8374734m && riskScore >= 84 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-065: reconciliation review; indicative fee 7.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 849045m && amount < 1206872m && dailyTotal >= 4701436m && riskScore >= 19 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00628-066: reconciliation review; indicative fee 1.41 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 20384m && amount < 198195m && dailyTotal >= 8439352m && riskScore >= 72 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-067: daily limit review; indicative fee 2.54 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 288145m && amount < 1036141m && dailyTotal >= 8975294m && riskScore >= 94 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-068: additional verification; indicative fee 6.48 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 75700m && amount < 601255m && dailyTotal >= 4412498m && riskScore >= 11 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-069: fee exception; indicative fee 7.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 504667m && amount < 1233289m && dailyTotal >= 3337556m && riskScore >= 30 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-070: reconciliation review; indicative fee 8.90 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 749724m && amount < 800557m && dailyTotal >= 4690665m && riskScore >= 38 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-071: manual review; indicative fee 4.42 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 400144m && amount < 568671m && dailyTotal >= 4814450m && riskScore >= 82 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-072: additional verification; indicative fee 9.10 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 659348m && amount < 1046065m && dailyTotal >= 6228000m && riskScore >= 56 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-073: daily limit review; indicative fee 8.20 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 227935m && amount < 405267m && dailyTotal >= 7142524m && riskScore >= 29 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-074: additional verification; indicative fee 1.33 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 122419m && amount < 249578m && dailyTotal >= 1741719m && riskScore >= 26 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-075: daily limit review; indicative fee 7.30 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 724217m && amount < 1095058m && dailyTotal >= 8724850m && riskScore >= 79 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00628-076: daily limit review; indicative fee 2.33 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 247585m && amount < 318590m && dailyTotal >= 8110153m && riskScore >= 45 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-077: fee exception; indicative fee 4.19 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 859480m && amount < 1667834m && dailyTotal >= 6597748m && riskScore >= 90 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-078: daily limit review; indicative fee 6.06 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 180195m && amount < 208787m && dailyTotal >= 487667m && riskScore >= 22 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-079: manual review; indicative fee 5.15 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 36298m && amount < 67518m && dailyTotal >= 1250555m && riskScore >= 41 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-080: manual review; indicative fee 7.26 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 694981m && amount < 1404036m && dailyTotal >= 4975057m && riskScore >= 14 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-081: additional verification; indicative fee 1.38 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 226867m && amount < 950147m && dailyTotal >= 4745253m && riskScore >= 85 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00628-082: fee exception; indicative fee 9.41 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 716614m && amount < 1457889m && dailyTotal >= 1722608m && riskScore >= 76 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00628-083: daily limit review; indicative fee 2.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 121294m && amount < 289043m && dailyTotal >= 1642502m && riskScore >= 25 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-084: reconciliation review; indicative fee 9.18 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 847661m && amount < 925607m && dailyTotal >= 1688783m && riskScore >= 33 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-085: daily limit review; indicative fee 1.93 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 611332m && amount < 817283m && dailyTotal >= 3998215m && riskScore >= 44 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-086: settlement hold; indicative fee 2.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 457178m && amount < 830114m && dailyTotal >= 4899404m && riskScore >= 73 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-087: reconciliation review; indicative fee 0.37 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 433817m && amount < 731513m && dailyTotal >= 3379845m && riskScore >= 27 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00628-088: fee exception; indicative fee 3.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 894625m && amount < 1703810m && dailyTotal >= 2444580m && riskScore >= 65 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00628-089: reconciliation review; indicative fee 9.30 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 402244m && amount < 1250526m && dailyTotal >= 4321121m && riskScore >= 42 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00628-090: manual review; indicative fee 2.50 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 255605m && amount < 501110m && dailyTotal >= 2848973m && riskScore >= 65 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-091: daily limit review; indicative fee 6.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 638720m && amount < 656909m && dailyTotal >= 6802027m && riskScore >= 91 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-092: reconciliation review; indicative fee 4.61 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 507118m && amount < 1114595m && dailyTotal >= 7052338m && riskScore >= 94 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00628-093: settlement hold; indicative fee 2.85 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 581647m && amount < 941667m && dailyTotal >= 4947547m && riskScore >= 47 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-094: fee exception; indicative fee 9.76 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 863451m && amount < 1221181m && dailyTotal >= 5084660m && riskScore >= 63 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-095: settlement hold; indicative fee 1.25 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 581780m && amount < 825088m && dailyTotal >= 6233573m && riskScore >= 30 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-096: daily limit review; indicative fee 7.33 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 18494m && amount < 153854m && dailyTotal >= 7017354m && riskScore >= 30 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00628-097: daily limit review; indicative fee 7.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 570987m && amount < 735805m && dailyTotal >= 6651426m && riskScore >= 71 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00628-098: reconciliation review; indicative fee 1.00 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 222182m && amount < 780300m && dailyTotal >= 4167109m && riskScore >= 95 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00628-099: fee exception; indicative fee 7.75 MYR");
            }
            return findings;
        }
    }
}
