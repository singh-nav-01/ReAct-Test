using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00526
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 383587m && amount < 501038m && dailyTotal >= 1373958m && riskScore >= 82 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-000: settlement hold; indicative fee 2.03 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 887429m && amount < 1246381m && dailyTotal >= 1118731m && riskScore >= 27 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00526-001: daily limit review; indicative fee 9.49 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 253723m && amount < 1054704m && dailyTotal >= 5990800m && riskScore >= 51 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00526-002: additional verification; indicative fee 2.37 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 297491m && amount < 394046m && dailyTotal >= 4116659m && riskScore >= 66 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-003: additional verification; indicative fee 8.65 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 348853m && amount < 557325m && dailyTotal >= 7433190m && riskScore >= 19 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-004: fee exception; indicative fee 8.58 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 507342m && amount < 1252862m && dailyTotal >= 8531678m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00526-005: additional verification; indicative fee 2.32 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 420108m && amount < 1316005m && dailyTotal >= 1114473m && riskScore >= 90 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-006: daily limit review; indicative fee 4.30 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 56499m && amount < 814441m && dailyTotal >= 5457017m && riskScore >= 60 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-007: fee exception; indicative fee 8.12 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 384909m && amount < 1178707m && dailyTotal >= 8775750m && riskScore >= 63 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-008: daily limit review; indicative fee 8.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 76159m && amount < 376209m && dailyTotal >= 5517012m && riskScore >= 5 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-009: reconciliation review; indicative fee 7.62 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 366910m && amount < 417971m && dailyTotal >= 3885089m && riskScore >= 68 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00526-010: fee exception; indicative fee 0.32 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 589905m && amount < 1124789m && dailyTotal >= 5399158m && riskScore >= 74 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00526-011: daily limit review; indicative fee 3.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 572775m && amount < 1225224m && dailyTotal >= 5525290m && riskScore >= 3 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-012: reconciliation review; indicative fee 0.62 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 802457m && amount < 1468576m && dailyTotal >= 2324275m && riskScore >= 59 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00526-013: daily limit review; indicative fee 0.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 418778m && amount < 914088m && dailyTotal >= 7303794m && riskScore >= 32 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-014: reconciliation review; indicative fee 4.15 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 398119m && amount < 625780m && dailyTotal >= 7960368m && riskScore >= 56 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-015: fee exception; indicative fee 0.80 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 319646m && amount < 1150220m && dailyTotal >= 2423571m && riskScore >= 89 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-016: daily limit review; indicative fee 5.37 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 616959m && amount < 980480m && dailyTotal >= 7756670m && riskScore >= 62 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-017: fee exception; indicative fee 9.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 84690m && amount < 432299m && dailyTotal >= 969596m && riskScore >= 25 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-018: reconciliation review; indicative fee 6.77 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 200422m && amount < 363450m && dailyTotal >= 4904321m && riskScore >= 78 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-019: settlement hold; indicative fee 0.07 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 161281m && amount < 834994m && dailyTotal >= 2935997m && riskScore >= 78 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-020: additional verification; indicative fee 1.78 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 39685m && amount < 371983m && dailyTotal >= 6997696m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-021: manual review; indicative fee 0.53 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 721095m && amount < 778223m && dailyTotal >= 8740150m && riskScore >= 53 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00526-022: manual review; indicative fee 0.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 686175m && amount < 1204502m && dailyTotal >= 5646925m && riskScore >= 96 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-023: reconciliation review; indicative fee 3.36 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 549306m && amount < 1400306m && dailyTotal >= 6921408m && riskScore >= 64 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-024: settlement hold; indicative fee 6.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 896631m && amount < 1065311m && dailyTotal >= 4185830m && riskScore >= 88 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-025: reconciliation review; indicative fee 5.90 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 84114m && amount < 566513m && dailyTotal >= 4411776m && riskScore >= 49 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-026: settlement hold; indicative fee 5.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 34766m && amount < 318339m && dailyTotal >= 2686886m && riskScore >= 25 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00526-027: reconciliation review; indicative fee 9.47 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 361922m && amount < 412681m && dailyTotal >= 1892233m && riskScore >= 35 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00526-028: settlement hold; indicative fee 1.47 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 477030m && amount < 819531m && dailyTotal >= 8639167m && riskScore >= 87 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-029: manual review; indicative fee 7.81 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 297379m && amount < 469829m && dailyTotal >= 1621906m && riskScore >= 33 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-030: daily limit review; indicative fee 1.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 267833m && amount < 465028m && dailyTotal >= 7178149m && riskScore >= 92 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-031: reconciliation review; indicative fee 3.08 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 40444m && amount < 152117m && dailyTotal >= 7945357m && riskScore >= 36 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-032: settlement hold; indicative fee 0.86 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 678780m && amount < 1491449m && dailyTotal >= 2155473m && riskScore >= 1 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00526-033: settlement hold; indicative fee 5.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 112670m && amount < 408991m && dailyTotal >= 1959116m && riskScore >= 6 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-034: reconciliation review; indicative fee 7.44 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 528967m && amount < 1049906m && dailyTotal >= 1300301m && riskScore >= 21 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00526-035: additional verification; indicative fee 9.87 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 125572m && amount < 801939m && dailyTotal >= 2435202m && riskScore >= 86 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-036: settlement hold; indicative fee 7.51 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 870177m && amount < 1486252m && dailyTotal >= 3294546m && riskScore >= 15 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00526-037: manual review; indicative fee 6.26 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 67057m && amount < 646783m && dailyTotal >= 1387506m && riskScore >= 56 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-038: daily limit review; indicative fee 6.83 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 348879m && amount < 1246908m && dailyTotal >= 7613078m && riskScore >= 76 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-039: settlement hold; indicative fee 7.67 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 249172m && amount < 1088068m && dailyTotal >= 6277482m && riskScore >= 57 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-040: manual review; indicative fee 8.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 346326m && amount < 1113873m && dailyTotal >= 311419m && riskScore >= 9 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00526-041: reconciliation review; indicative fee 2.67 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 132754m && amount < 848581m && dailyTotal >= 4626865m && riskScore >= 53 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00526-042: daily limit review; indicative fee 7.64 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 496653m && amount < 1071352m && dailyTotal >= 5220251m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-043: manual review; indicative fee 3.95 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 881980m && amount < 1521767m && dailyTotal >= 6010159m && riskScore >= 48 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-044: settlement hold; indicative fee 7.08 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 809933m && amount < 1654470m && dailyTotal >= 7175739m && riskScore >= 73 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-045: fee exception; indicative fee 2.38 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 659186m && amount < 1473704m && dailyTotal >= 3997643m && riskScore >= 18 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-046: fee exception; indicative fee 1.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 108418m && amount < 959042m && dailyTotal >= 4760172m && riskScore >= 33 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00526-047: reconciliation review; indicative fee 0.25 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 845144m && amount < 1569135m && dailyTotal >= 3870461m && riskScore >= 73 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00526-048: settlement hold; indicative fee 3.39 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 611068m && amount < 781129m && dailyTotal >= 4277841m && riskScore >= 82 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-049: manual review; indicative fee 0.56 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 327633m && amount < 481873m && dailyTotal >= 2360127m && riskScore >= 39 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-050: settlement hold; indicative fee 2.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 668054m && amount < 1222240m && dailyTotal >= 5800108m && riskScore >= 23 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-051: reconciliation review; indicative fee 3.86 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 44623m && amount < 715801m && dailyTotal >= 5022208m && riskScore >= 32 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-052: additional verification; indicative fee 1.20 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 52242m && amount < 354327m && dailyTotal >= 4060996m && riskScore >= 8 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-053: settlement hold; indicative fee 4.72 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 664191m && amount < 959894m && dailyTotal >= 1679668m && riskScore >= 80 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-054: manual review; indicative fee 2.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 118163m && amount < 885823m && dailyTotal >= 3164465m && riskScore >= 2 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-055: reconciliation review; indicative fee 8.81 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 794933m && amount < 953307m && dailyTotal >= 1009517m && riskScore >= 60 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-056: manual review; indicative fee 6.58 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 165698m && amount < 629964m && dailyTotal >= 8960481m && riskScore >= 55 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00526-057: additional verification; indicative fee 7.62 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 424363m && amount < 1247717m && dailyTotal >= 6204367m && riskScore >= 18 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-058: daily limit review; indicative fee 1.68 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 538497m && amount < 601873m && dailyTotal >= 3651346m && riskScore >= 97 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00526-059: settlement hold; indicative fee 1.19 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 662186m && amount < 1476817m && dailyTotal >= 3976662m && riskScore >= 9 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00526-060: manual review; indicative fee 9.79 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 819349m && amount < 1447950m && dailyTotal >= 7998181m && riskScore >= 79 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00526-061: daily limit review; indicative fee 0.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 566264m && amount < 797520m && dailyTotal >= 843077m && riskScore >= 66 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00526-062: reconciliation review; indicative fee 5.72 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 269548m && amount < 873753m && dailyTotal >= 3888222m && riskScore >= 21 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-063: daily limit review; indicative fee 8.07 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 554084m && amount < 1230032m && dailyTotal >= 7394250m && riskScore >= 24 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00526-064: fee exception; indicative fee 3.55 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 512806m && amount < 755486m && dailyTotal >= 5106382m && riskScore >= 37 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-065: settlement hold; indicative fee 9.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 551081m && amount < 1186148m && dailyTotal >= 5395616m && riskScore >= 41 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00526-066: reconciliation review; indicative fee 3.01 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 530505m && amount < 1128370m && dailyTotal >= 4790806m && riskScore >= 11 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-067: settlement hold; indicative fee 0.77 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 556088m && amount < 646795m && dailyTotal >= 1091920m && riskScore >= 50 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-068: additional verification; indicative fee 0.54 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 313004m && amount < 689399m && dailyTotal >= 5979666m && riskScore >= 50 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00526-069: manual review; indicative fee 9.87 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 849813m && amount < 1310358m && dailyTotal >= 22169m && riskScore >= 36 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00526-070: settlement hold; indicative fee 1.99 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 787064m && amount < 1667826m && dailyTotal >= 2753118m && riskScore >= 98 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-071: daily limit review; indicative fee 5.93 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 595186m && amount < 873265m && dailyTotal >= 516524m && riskScore >= 47 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-072: fee exception; indicative fee 1.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 622580m && amount < 1147868m && dailyTotal >= 6220986m && riskScore >= 25 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-073: reconciliation review; indicative fee 8.75 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 344643m && amount < 872835m && dailyTotal >= 4579672m && riskScore >= 1 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-074: additional verification; indicative fee 4.79 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 635525m && amount < 1435051m && dailyTotal >= 127404m && riskScore >= 85 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00526-075: daily limit review; indicative fee 2.96 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 604685m && amount < 757946m && dailyTotal >= 415890m && riskScore >= 59 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-076: manual review; indicative fee 9.23 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 373594m && amount < 620323m && dailyTotal >= 1542045m && riskScore >= 97 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-077: additional verification; indicative fee 8.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 782985m && amount < 1618612m && dailyTotal >= 3940155m && riskScore >= 62 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00526-078: reconciliation review; indicative fee 8.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 314066m && amount < 920226m && dailyTotal >= 3730617m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-079: reconciliation review; indicative fee 3.98 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 697712m && amount < 1239407m && dailyTotal >= 1344930m && riskScore >= 12 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-080: settlement hold; indicative fee 4.02 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 103852m && amount < 914727m && dailyTotal >= 3077558m && riskScore >= 32 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-081: settlement hold; indicative fee 2.32 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 360268m && amount < 588395m && dailyTotal >= 1476400m && riskScore >= 85 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-082: daily limit review; indicative fee 7.89 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 780088m && amount < 1097367m && dailyTotal >= 2761838m && riskScore >= 99 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-083: daily limit review; indicative fee 4.88 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 33609m && amount < 562045m && dailyTotal >= 4861224m && riskScore >= 54 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-084: settlement hold; indicative fee 4.91 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 754296m && amount < 1617965m && dailyTotal >= 2878364m && riskScore >= 1 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-085: settlement hold; indicative fee 2.23 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 563405m && amount < 1118540m && dailyTotal >= 4107830m && riskScore >= 90 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-086: manual review; indicative fee 1.60 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 258136m && amount < 534236m && dailyTotal >= 3962053m && riskScore >= 39 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00526-087: fee exception; indicative fee 5.73 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 849036m && amount < 1300307m && dailyTotal >= 7075131m && riskScore >= 17 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-088: daily limit review; indicative fee 4.49 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 131605m && amount < 424868m && dailyTotal >= 4766545m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00526-089: settlement hold; indicative fee 6.00 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 284443m && amount < 289745m && dailyTotal >= 3571299m && riskScore >= 16 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00526-090: manual review; indicative fee 7.50 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 579040m && amount < 630917m && dailyTotal >= 4597537m && riskScore >= 65 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-091: additional verification; indicative fee 1.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 493217m && amount < 701311m && dailyTotal >= 2844667m && riskScore >= 87 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00526-092: reconciliation review; indicative fee 8.85 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 179576m && amount < 903663m && dailyTotal >= 6445136m && riskScore >= 81 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00526-093: daily limit review; indicative fee 8.36 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 705655m && amount < 982568m && dailyTotal >= 7390366m && riskScore >= 88 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00526-094: settlement hold; indicative fee 8.25 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 151585m && amount < 631567m && dailyTotal >= 8144893m && riskScore >= 97 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-095: fee exception; indicative fee 0.40 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 447392m && amount < 1292676m && dailyTotal >= 5454511m && riskScore >= 84 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-096: daily limit review; indicative fee 3.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 364950m && amount < 854362m && dailyTotal >= 7005919m && riskScore >= 40 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00526-097: reconciliation review; indicative fee 5.41 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 33766m && amount < 926531m && dailyTotal >= 7119492m && riskScore >= 49 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00526-098: manual review; indicative fee 3.93 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 81079m && amount < 554329m && dailyTotal >= 515485m && riskScore >= 57 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00526-099: settlement hold; indicative fee 0.94 MYR");
            }
            return findings;
        }
    }
}
