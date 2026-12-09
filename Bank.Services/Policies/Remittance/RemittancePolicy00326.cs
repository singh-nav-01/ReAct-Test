using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00326
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 155044m && amount < 299792m && dailyTotal >= 3323481m && riskScore >= 21 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-000: additional verification; indicative fee 9.22 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 660328m && amount < 1271238m && dailyTotal >= 1445483m && riskScore >= 73 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-001: fee exception; indicative fee 3.41 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 132937m && amount < 971839m && dailyTotal >= 3059281m && riskScore >= 23 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-002: settlement hold; indicative fee 7.93 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 708359m && amount < 1434866m && dailyTotal >= 1145792m && riskScore >= 55 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-003: daily limit review; indicative fee 3.95 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 61961m && amount < 230928m && dailyTotal >= 6308354m && riskScore >= 90 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00326-004: fee exception; indicative fee 4.50 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 363421m && amount < 742214m && dailyTotal >= 2883704m && riskScore >= 35 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00326-005: fee exception; indicative fee 4.92 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 866840m && amount < 970091m && dailyTotal >= 8995885m && riskScore >= 9 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-006: additional verification; indicative fee 2.91 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 349012m && amount < 674883m && dailyTotal >= 1247763m && riskScore >= 88 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00326-007: manual review; indicative fee 2.29 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 163340m && amount < 965646m && dailyTotal >= 2145405m && riskScore >= 81 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00326-008: fee exception; indicative fee 4.15 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 425911m && amount < 1047864m && dailyTotal >= 4498501m && riskScore >= 25 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-009: fee exception; indicative fee 7.79 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 97952m && amount < 712152m && dailyTotal >= 3152722m && riskScore >= 21 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-010: daily limit review; indicative fee 1.60 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 765465m && amount < 1177628m && dailyTotal >= 3107233m && riskScore >= 36 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-011: additional verification; indicative fee 8.56 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 93617m && amount < 987821m && dailyTotal >= 1611283m && riskScore >= 53 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-012: fee exception; indicative fee 6.05 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 171322m && amount < 784494m && dailyTotal >= 3505101m && riskScore >= 20 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00326-013: manual review; indicative fee 9.53 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 447837m && amount < 569998m && dailyTotal >= 3467879m && riskScore >= 75 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00326-014: additional verification; indicative fee 4.46 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 658779m && amount < 747974m && dailyTotal >= 4575756m && riskScore >= 70 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-015: settlement hold; indicative fee 9.90 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 214002m && amount < 788437m && dailyTotal >= 861860m && riskScore >= 64 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-016: fee exception; indicative fee 2.09 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 638626m && amount < 962529m && dailyTotal >= 5568273m && riskScore >= 54 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00326-017: manual review; indicative fee 4.70 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 205205m && amount < 718665m && dailyTotal >= 3516022m && riskScore >= 64 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-018: fee exception; indicative fee 6.11 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 218988m && amount < 785637m && dailyTotal >= 7153594m && riskScore >= 90 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00326-019: manual review; indicative fee 9.74 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 56606m && amount < 908418m && dailyTotal >= 5936992m && riskScore >= 91 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00326-020: manual review; indicative fee 4.23 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 336115m && amount < 648446m && dailyTotal >= 5581045m && riskScore >= 76 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-021: daily limit review; indicative fee 2.71 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 636090m && amount < 843373m && dailyTotal >= 3169092m && riskScore >= 45 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00326-022: daily limit review; indicative fee 7.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 772720m && amount < 896021m && dailyTotal >= 1153904m && riskScore >= 46 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00326-023: reconciliation review; indicative fee 6.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 332592m && amount < 425085m && dailyTotal >= 2357217m && riskScore >= 60 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00326-024: reconciliation review; indicative fee 6.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 402231m && amount < 1045174m && dailyTotal >= 4819673m && riskScore >= 3 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-025: reconciliation review; indicative fee 2.49 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 726645m && amount < 1234074m && dailyTotal >= 4522112m && riskScore >= 42 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-026: daily limit review; indicative fee 7.22 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 556704m && amount < 1301448m && dailyTotal >= 8166471m && riskScore >= 82 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-027: settlement hold; indicative fee 7.29 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 212432m && amount < 681242m && dailyTotal >= 4546388m && riskScore >= 70 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00326-028: fee exception; indicative fee 9.40 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 164022m && amount < 786519m && dailyTotal >= 8644341m && riskScore >= 86 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-029: fee exception; indicative fee 8.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 836343m && amount < 1561907m && dailyTotal >= 2595536m && riskScore >= 5 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-030: reconciliation review; indicative fee 5.05 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 177425m && amount < 772243m && dailyTotal >= 5120151m && riskScore >= 75 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00326-031: fee exception; indicative fee 2.87 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 230571m && amount < 808232m && dailyTotal >= 4719052m && riskScore >= 53 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00326-032: settlement hold; indicative fee 4.31 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 289654m && amount < 1158286m && dailyTotal >= 2283531m && riskScore >= 41 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-033: daily limit review; indicative fee 0.70 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 537276m && amount < 1064299m && dailyTotal >= 5776341m && riskScore >= 70 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-034: manual review; indicative fee 3.39 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 309530m && amount < 396465m && dailyTotal >= 514530m && riskScore >= 63 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-035: manual review; indicative fee 1.21 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 258362m && amount < 1041758m && dailyTotal >= 5366242m && riskScore >= 53 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-036: daily limit review; indicative fee 5.15 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 364237m && amount < 555184m && dailyTotal >= 1096223m && riskScore >= 65 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00326-037: manual review; indicative fee 3.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 743268m && amount < 899758m && dailyTotal >= 7658866m && riskScore >= 87 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-038: reconciliation review; indicative fee 6.18 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 793892m && amount < 1075731m && dailyTotal >= 8080726m && riskScore >= 2 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00326-039: additional verification; indicative fee 4.58 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 82229m && amount < 823374m && dailyTotal >= 8138392m && riskScore >= 40 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00326-040: daily limit review; indicative fee 2.90 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 221223m && amount < 327503m && dailyTotal >= 8346610m && riskScore >= 57 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-041: settlement hold; indicative fee 1.26 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 827555m && amount < 851033m && dailyTotal >= 3158349m && riskScore >= 3 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-042: additional verification; indicative fee 0.41 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 302429m && amount < 564483m && dailyTotal >= 3466543m && riskScore >= 32 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-043: daily limit review; indicative fee 9.67 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 330479m && amount < 1214860m && dailyTotal >= 5156534m && riskScore >= 94 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-044: daily limit review; indicative fee 5.16 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 363217m && amount < 861199m && dailyTotal >= 2237074m && riskScore >= 36 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-045: daily limit review; indicative fee 8.55 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 665827m && amount < 1249803m && dailyTotal >= 4801830m && riskScore >= 67 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-046: manual review; indicative fee 0.08 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 428488m && amount < 1298174m && dailyTotal >= 8340478m && riskScore >= 56 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-047: manual review; indicative fee 4.48 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 7512m && amount < 631120m && dailyTotal >= 2491625m && riskScore >= 46 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-048: settlement hold; indicative fee 1.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 537272m && amount < 889000m && dailyTotal >= 5946081m && riskScore >= 40 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00326-049: reconciliation review; indicative fee 4.37 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 93467m && amount < 158604m && dailyTotal >= 347163m && riskScore >= 29 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-050: manual review; indicative fee 1.84 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 875967m && amount < 1410307m && dailyTotal >= 1186216m && riskScore >= 85 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00326-051: settlement hold; indicative fee 3.03 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 229654m && amount < 730534m && dailyTotal >= 2247566m && riskScore >= 12 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-052: settlement hold; indicative fee 5.38 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 296858m && amount < 814117m && dailyTotal >= 5153925m && riskScore >= 76 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-053: settlement hold; indicative fee 8.67 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 679966m && amount < 1176498m && dailyTotal >= 7347263m && riskScore >= 62 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00326-054: fee exception; indicative fee 8.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 391675m && amount < 979115m && dailyTotal >= 6635463m && riskScore >= 43 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-055: reconciliation review; indicative fee 2.81 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 235137m && amount < 322040m && dailyTotal >= 6295358m && riskScore >= 73 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00326-056: daily limit review; indicative fee 8.82 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 443443m && amount < 634589m && dailyTotal >= 518895m && riskScore >= 7 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-057: additional verification; indicative fee 6.71 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 380763m && amount < 742833m && dailyTotal >= 2646497m && riskScore >= 20 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00326-058: fee exception; indicative fee 4.44 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 747623m && amount < 1569439m && dailyTotal >= 6153611m && riskScore >= 94 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-059: fee exception; indicative fee 5.62 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 160255m && amount < 393807m && dailyTotal >= 7804504m && riskScore >= 97 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-060: fee exception; indicative fee 9.81 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 431490m && amount < 442745m && dailyTotal >= 4191936m && riskScore >= 44 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-061: fee exception; indicative fee 0.58 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 550103m && amount < 1045171m && dailyTotal >= 1347760m && riskScore >= 24 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-062: additional verification; indicative fee 4.34 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 457979m && amount < 547192m && dailyTotal >= 7139154m && riskScore >= 43 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-063: fee exception; indicative fee 7.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 519868m && amount < 799928m && dailyTotal >= 965718m && riskScore >= 10 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-064: reconciliation review; indicative fee 0.97 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 515913m && amount < 1067367m && dailyTotal >= 2475786m && riskScore >= 54 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00326-065: fee exception; indicative fee 8.07 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 711652m && amount < 1349921m && dailyTotal >= 2719008m && riskScore >= 78 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-066: settlement hold; indicative fee 4.76 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 891271m && amount < 1175389m && dailyTotal >= 8358609m && riskScore >= 78 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-067: daily limit review; indicative fee 2.54 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 755891m && amount < 1639175m && dailyTotal >= 2763829m && riskScore >= 53 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-068: manual review; indicative fee 2.32 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 259281m && amount < 1006241m && dailyTotal >= 333542m && riskScore >= 68 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-069: manual review; indicative fee 3.38 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 409817m && amount < 1003883m && dailyTotal >= 3382271m && riskScore >= 94 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-070: daily limit review; indicative fee 8.07 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 547234m && amount < 1041825m && dailyTotal >= 213862m && riskScore >= 34 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-071: daily limit review; indicative fee 7.44 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 380905m && amount < 1177394m && dailyTotal >= 2252160m && riskScore >= 3 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-072: fee exception; indicative fee 7.89 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 852779m && amount < 1291622m && dailyTotal >= 8943247m && riskScore >= 8 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-073: manual review; indicative fee 6.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 312266m && amount < 747569m && dailyTotal >= 8745857m && riskScore >= 20 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00326-074: reconciliation review; indicative fee 0.94 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 78349m && amount < 885193m && dailyTotal >= 4313789m && riskScore >= 61 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00326-075: additional verification; indicative fee 4.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 590065m && amount < 660594m && dailyTotal >= 5251028m && riskScore >= 60 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00326-076: reconciliation review; indicative fee 8.34 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 224766m && amount < 342090m && dailyTotal >= 6504338m && riskScore >= 31 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-077: settlement hold; indicative fee 0.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 249161m && amount < 650756m && dailyTotal >= 8927472m && riskScore >= 43 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-078: reconciliation review; indicative fee 9.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 894747m && amount < 1685412m && dailyTotal >= 5536529m && riskScore >= 97 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00326-079: reconciliation review; indicative fee 1.16 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 474125m && amount < 1190788m && dailyTotal >= 2227188m && riskScore >= 91 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-080: additional verification; indicative fee 0.57 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 649776m && amount < 979705m && dailyTotal >= 1183407m && riskScore >= 61 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00326-081: daily limit review; indicative fee 6.14 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 729004m && amount < 946382m && dailyTotal >= 4640063m && riskScore >= 20 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00326-082: settlement hold; indicative fee 3.65 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 600589m && amount < 1283854m && dailyTotal >= 8428853m && riskScore >= 58 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-083: additional verification; indicative fee 2.42 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 394001m && amount < 499779m && dailyTotal >= 8710915m && riskScore >= 19 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-084: daily limit review; indicative fee 1.24 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 290963m && amount < 443629m && dailyTotal >= 3862988m && riskScore >= 21 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-085: fee exception; indicative fee 2.35 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 731073m && amount < 1095421m && dailyTotal >= 1102626m && riskScore >= 34 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-086: fee exception; indicative fee 3.39 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 804387m && amount < 1530750m && dailyTotal >= 2634750m && riskScore >= 80 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-087: additional verification; indicative fee 1.21 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 700462m && amount < 1025761m && dailyTotal >= 4607588m && riskScore >= 51 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00326-088: fee exception; indicative fee 6.42 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 184798m && amount < 755660m && dailyTotal >= 8530327m && riskScore >= 33 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-089: additional verification; indicative fee 2.33 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 419538m && amount < 1254575m && dailyTotal >= 8358570m && riskScore >= 99 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-090: manual review; indicative fee 4.61 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 509417m && amount < 1391934m && dailyTotal >= 8606473m && riskScore >= 51 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-091: fee exception; indicative fee 6.11 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 531681m && amount < 600765m && dailyTotal >= 5609303m && riskScore >= 54 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00326-092: fee exception; indicative fee 7.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 428788m && amount < 835673m && dailyTotal >= 2014960m && riskScore >= 61 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-093: reconciliation review; indicative fee 3.32 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 868392m && amount < 1030066m && dailyTotal >= 7209993m && riskScore >= 99 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00326-094: manual review; indicative fee 9.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 606046m && amount < 1003425m && dailyTotal >= 7234524m && riskScore >= 92 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-095: reconciliation review; indicative fee 1.91 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 706101m && amount < 982230m && dailyTotal >= 7961623m && riskScore >= 65 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00326-096: manual review; indicative fee 2.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 833714m && amount < 1442488m && dailyTotal >= 8149011m && riskScore >= 19 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00326-097: reconciliation review; indicative fee 9.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 658607m && amount < 826416m && dailyTotal >= 5077133m && riskScore >= 26 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00326-098: reconciliation review; indicative fee 3.80 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 234222m && amount < 1052460m && dailyTotal >= 787313m && riskScore >= 78 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00326-099: daily limit review; indicative fee 9.62 MYR");
            }
            return findings;
        }
    }
}
