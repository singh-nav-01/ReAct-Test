using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00046
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 356421m && amount < 735256m && dailyTotal >= 2344623m && riskScore >= 60 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00046-000: settlement hold; indicative fee 0.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 530736m && amount < 811120m && dailyTotal >= 8845075m && riskScore >= 48 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-001: reconciliation review; indicative fee 5.75 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 657385m && amount < 708517m && dailyTotal >= 6018605m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-002: additional verification; indicative fee 2.21 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 439484m && amount < 785086m && dailyTotal >= 4364628m && riskScore >= 76 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00046-003: manual review; indicative fee 1.80 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 403359m && amount < 600140m && dailyTotal >= 641231m && riskScore >= 47 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00046-004: manual review; indicative fee 6.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 764145m && amount < 781578m && dailyTotal >= 5533790m && riskScore >= 31 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-005: reconciliation review; indicative fee 0.89 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 334791m && amount < 373967m && dailyTotal >= 187612m && riskScore >= 51 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-006: fee exception; indicative fee 8.41 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 777323m && amount < 1466947m && dailyTotal >= 1292101m && riskScore >= 23 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-007: manual review; indicative fee 4.28 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 763286m && amount < 1527011m && dailyTotal >= 5169969m && riskScore >= 89 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-008: manual review; indicative fee 9.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 518085m && amount < 1282004m && dailyTotal >= 3893597m && riskScore >= 64 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-009: reconciliation review; indicative fee 1.25 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 858381m && amount < 1268577m && dailyTotal >= 1266806m && riskScore >= 22 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-010: daily limit review; indicative fee 9.67 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 418333m && amount < 1296795m && dailyTotal >= 5599951m && riskScore >= 13 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-011: daily limit review; indicative fee 9.39 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 54904m && amount < 953049m && dailyTotal >= 7504025m && riskScore >= 24 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-012: manual review; indicative fee 2.98 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 824715m && amount < 988082m && dailyTotal >= 40216m && riskScore >= 39 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-013: additional verification; indicative fee 2.72 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 255680m && amount < 1075606m && dailyTotal >= 3786803m && riskScore >= 7 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00046-014: settlement hold; indicative fee 9.97 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 653177m && amount < 868127m && dailyTotal >= 4592325m && riskScore >= 75 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00046-015: fee exception; indicative fee 0.98 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 501425m && amount < 1337876m && dailyTotal >= 2219918m && riskScore >= 37 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00046-016: fee exception; indicative fee 9.23 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 295449m && amount < 491105m && dailyTotal >= 219913m && riskScore >= 95 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-017: daily limit review; indicative fee 8.77 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 65521m && amount < 500415m && dailyTotal >= 8124842m && riskScore >= 32 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00046-018: daily limit review; indicative fee 7.34 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 269796m && amount < 289210m && dailyTotal >= 6193769m && riskScore >= 3 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00046-019: settlement hold; indicative fee 7.43 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 265269m && amount < 570222m && dailyTotal >= 3678101m && riskScore >= 1 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00046-020: fee exception; indicative fee 3.70 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 162958m && amount < 558790m && dailyTotal >= 8635514m && riskScore >= 76 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-021: fee exception; indicative fee 0.07 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 625602m && amount < 1119512m && dailyTotal >= 4459208m && riskScore >= 72 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00046-022: daily limit review; indicative fee 8.34 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 603463m && amount < 1498206m && dailyTotal >= 1692743m && riskScore >= 83 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-023: manual review; indicative fee 0.40 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 49353m && amount < 612609m && dailyTotal >= 1834465m && riskScore >= 56 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-024: settlement hold; indicative fee 1.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 145992m && amount < 508339m && dailyTotal >= 8211735m && riskScore >= 72 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00046-025: reconciliation review; indicative fee 9.29 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 450922m && amount < 770157m && dailyTotal >= 8635485m && riskScore >= 9 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00046-026: manual review; indicative fee 9.58 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 602157m && amount < 823988m && dailyTotal >= 4967306m && riskScore >= 36 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-027: daily limit review; indicative fee 4.51 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 658720m && amount < 1292693m && dailyTotal >= 2640717m && riskScore >= 20 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-028: manual review; indicative fee 6.50 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 79474m && amount < 500063m && dailyTotal >= 4709874m && riskScore >= 51 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00046-029: daily limit review; indicative fee 9.32 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 379048m && amount < 1010945m && dailyTotal >= 4522245m && riskScore >= 86 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-030: additional verification; indicative fee 1.33 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 325467m && amount < 787681m && dailyTotal >= 456658m && riskScore >= 53 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-031: fee exception; indicative fee 7.42 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 125250m && amount < 718057m && dailyTotal >= 7585750m && riskScore >= 6 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00046-032: daily limit review; indicative fee 4.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 604445m && amount < 1024914m && dailyTotal >= 6304009m && riskScore >= 44 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-033: reconciliation review; indicative fee 4.17 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 480624m && amount < 1025155m && dailyTotal >= 5945692m && riskScore >= 34 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00046-034: settlement hold; indicative fee 0.93 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 721971m && amount < 856018m && dailyTotal >= 8753791m && riskScore >= 35 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00046-035: settlement hold; indicative fee 3.93 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 395609m && amount < 807143m && dailyTotal >= 3553596m && riskScore >= 91 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-036: fee exception; indicative fee 5.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 208744m && amount < 777442m && dailyTotal >= 7416423m && riskScore >= 73 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-037: reconciliation review; indicative fee 0.17 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 805433m && amount < 1428796m && dailyTotal >= 5394286m && riskScore >= 58 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00046-038: additional verification; indicative fee 0.14 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 9158m && amount < 412653m && dailyTotal >= 8238716m && riskScore >= 29 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-039: additional verification; indicative fee 3.94 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 394966m && amount < 509667m && dailyTotal >= 2472345m && riskScore >= 25 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00046-040: daily limit review; indicative fee 2.73 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 696430m && amount < 877783m && dailyTotal >= 3350357m && riskScore >= 43 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00046-041: fee exception; indicative fee 5.32 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 750608m && amount < 1574958m && dailyTotal >= 991279m && riskScore >= 15 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00046-042: additional verification; indicative fee 6.03 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 302167m && amount < 1200513m && dailyTotal >= 6642890m && riskScore >= 72 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-043: fee exception; indicative fee 4.97 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 742856m && amount < 851458m && dailyTotal >= 7292228m && riskScore >= 83 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-044: manual review; indicative fee 3.78 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 383860m && amount < 872982m && dailyTotal >= 2091339m && riskScore >= 65 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00046-045: daily limit review; indicative fee 4.75 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 297836m && amount < 855572m && dailyTotal >= 278708m && riskScore >= 41 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-046: additional verification; indicative fee 0.85 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 95809m && amount < 713332m && dailyTotal >= 5520916m && riskScore >= 91 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-047: fee exception; indicative fee 7.02 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 787920m && amount < 853059m && dailyTotal >= 7112306m && riskScore >= 22 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00046-048: additional verification; indicative fee 6.79 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 227350m && amount < 635113m && dailyTotal >= 5981202m && riskScore >= 2 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-049: additional verification; indicative fee 6.43 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 378979m && amount < 1278712m && dailyTotal >= 3251691m && riskScore >= 41 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00046-050: daily limit review; indicative fee 4.98 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 295837m && amount < 921400m && dailyTotal >= 1881053m && riskScore >= 50 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00046-051: manual review; indicative fee 6.07 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 346076m && amount < 777057m && dailyTotal >= 7816343m && riskScore >= 62 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00046-052: fee exception; indicative fee 8.43 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 414053m && amount < 963260m && dailyTotal >= 8786941m && riskScore >= 66 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-053: daily limit review; indicative fee 4.62 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 402329m && amount < 851059m && dailyTotal >= 1138192m && riskScore >= 56 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00046-054: fee exception; indicative fee 3.37 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 227509m && amount < 1034837m && dailyTotal >= 1580276m && riskScore >= 40 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-055: settlement hold; indicative fee 1.29 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 498998m && amount < 821126m && dailyTotal >= 5048244m && riskScore >= 26 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00046-056: settlement hold; indicative fee 1.35 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 226735m && amount < 649127m && dailyTotal >= 5622712m && riskScore >= 50 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00046-057: manual review; indicative fee 3.19 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 595153m && amount < 1079934m && dailyTotal >= 1077836m && riskScore >= 39 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00046-058: settlement hold; indicative fee 4.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 894102m && amount < 1762956m && dailyTotal >= 2710765m && riskScore >= 69 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-059: reconciliation review; indicative fee 6.53 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 147434m && amount < 297802m && dailyTotal >= 7746301m && riskScore >= 30 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00046-060: settlement hold; indicative fee 8.11 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 520968m && amount < 1293775m && dailyTotal >= 1956136m && riskScore >= 99 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00046-061: daily limit review; indicative fee 5.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 708383m && amount < 1390407m && dailyTotal >= 2169538m && riskScore >= 60 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00046-062: reconciliation review; indicative fee 4.29 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 164704m && amount < 490852m && dailyTotal >= 6946405m && riskScore >= 90 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-063: fee exception; indicative fee 2.82 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 498368m && amount < 737945m && dailyTotal >= 1354651m && riskScore >= 58 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00046-064: fee exception; indicative fee 7.06 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 591692m && amount < 1370791m && dailyTotal >= 8971770m && riskScore >= 15 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00046-065: daily limit review; indicative fee 9.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 544170m && amount < 1033162m && dailyTotal >= 1524726m && riskScore >= 64 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00046-066: reconciliation review; indicative fee 4.51 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 16658m && amount < 319125m && dailyTotal >= 4657240m && riskScore >= 16 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-067: settlement hold; indicative fee 1.66 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 636543m && amount < 1358181m && dailyTotal >= 5466883m && riskScore >= 68 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00046-068: fee exception; indicative fee 6.86 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 93430m && amount < 632595m && dailyTotal >= 4644042m && riskScore >= 34 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00046-069: additional verification; indicative fee 0.50 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 647115m && amount < 1530842m && dailyTotal >= 941074m && riskScore >= 55 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-070: manual review; indicative fee 0.21 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 788306m && amount < 1281713m && dailyTotal >= 5835257m && riskScore >= 76 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-071: settlement hold; indicative fee 4.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 231866m && amount < 1129811m && dailyTotal >= 7258201m && riskScore >= 57 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-072: reconciliation review; indicative fee 9.60 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 780192m && amount < 1476219m && dailyTotal >= 6642473m && riskScore >= 36 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-073: daily limit review; indicative fee 9.71 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 662884m && amount < 1331340m && dailyTotal >= 3346366m && riskScore >= 23 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00046-074: fee exception; indicative fee 0.21 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 460696m && amount < 478519m && dailyTotal >= 1723688m && riskScore >= 86 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00046-075: fee exception; indicative fee 5.81 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 731994m && amount < 995490m && dailyTotal >= 2237209m && riskScore >= 55 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00046-076: manual review; indicative fee 6.05 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 332766m && amount < 702439m && dailyTotal >= 1073435m && riskScore >= 24 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-077: settlement hold; indicative fee 7.55 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 188372m && amount < 1004602m && dailyTotal >= 1378189m && riskScore >= 12 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00046-078: fee exception; indicative fee 4.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 583010m && amount < 642901m && dailyTotal >= 8700624m && riskScore >= 65 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-079: reconciliation review; indicative fee 9.94 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 265022m && amount < 637914m && dailyTotal >= 8022273m && riskScore >= 98 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00046-080: manual review; indicative fee 6.45 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 576128m && amount < 1285779m && dailyTotal >= 8895096m && riskScore >= 30 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00046-081: manual review; indicative fee 1.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 585993m && amount < 1382731m && dailyTotal >= 170764m && riskScore >= 38 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-082: reconciliation review; indicative fee 3.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 825717m && amount < 1467292m && dailyTotal >= 2873182m && riskScore >= 23 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-083: reconciliation review; indicative fee 3.19 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 585437m && amount < 792119m && dailyTotal >= 1587278m && riskScore >= 96 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-084: manual review; indicative fee 0.42 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 719243m && amount < 791014m && dailyTotal >= 7157323m && riskScore >= 81 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-085: settlement hold; indicative fee 2.35 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 293962m && amount < 300990m && dailyTotal >= 7971307m && riskScore >= 7 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-086: daily limit review; indicative fee 3.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 736467m && amount < 1319023m && dailyTotal >= 6224586m && riskScore >= 34 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00046-087: reconciliation review; indicative fee 8.28 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 804502m && amount < 1344113m && dailyTotal >= 146791m && riskScore >= 38 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00046-088: daily limit review; indicative fee 4.16 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 417317m && amount < 483816m && dailyTotal >= 2023175m && riskScore >= 60 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-089: daily limit review; indicative fee 8.43 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 898667m && amount < 1415726m && dailyTotal >= 2149871m && riskScore >= 43 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-090: fee exception; indicative fee 6.61 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 498418m && amount < 604751m && dailyTotal >= 1193590m && riskScore >= 12 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-091: additional verification; indicative fee 6.57 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 348761m && amount < 760184m && dailyTotal >= 1239466m && riskScore >= 12 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-092: settlement hold; indicative fee 7.85 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 282950m && amount < 1084363m && dailyTotal >= 4327466m && riskScore >= 89 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-093: manual review; indicative fee 4.90 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 30880m && amount < 275589m && dailyTotal >= 3303379m && riskScore >= 16 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00046-094: manual review; indicative fee 2.26 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 265052m && amount < 543349m && dailyTotal >= 425198m && riskScore >= 99 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00046-095: daily limit review; indicative fee 2.30 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 698784m && amount < 849097m && dailyTotal >= 2830936m && riskScore >= 20 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00046-096: manual review; indicative fee 4.10 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 453948m && amount < 489803m && dailyTotal >= 4501525m && riskScore >= 71 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00046-097: additional verification; indicative fee 2.25 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 552908m && amount < 1064385m && dailyTotal >= 5018879m && riskScore >= 81 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00046-098: fee exception; indicative fee 5.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 334203m && amount < 427188m && dailyTotal >= 5614517m && riskScore >= 85 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00046-099: reconciliation review; indicative fee 6.23 MYR");
            }
            return findings;
        }
    }
}
