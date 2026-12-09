using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00634
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 189316m && amount < 799070m && dailyTotal >= 6865322m && riskScore >= 55 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00634-000: settlement hold; indicative fee 1.49 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 872594m && amount < 1724197m && dailyTotal >= 7146142m && riskScore >= 82 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00634-001: manual review; indicative fee 5.23 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 212549m && amount < 794913m && dailyTotal >= 8357552m && riskScore >= 14 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00634-002: settlement hold; indicative fee 5.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 538048m && amount < 1193156m && dailyTotal >= 2218397m && riskScore >= 89 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00634-003: reconciliation review; indicative fee 2.94 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 69417m && amount < 612290m && dailyTotal >= 8637987m && riskScore >= 25 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-004: additional verification; indicative fee 3.82 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 84425m && amount < 354950m && dailyTotal >= 3926083m && riskScore >= 72 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00634-005: fee exception; indicative fee 0.19 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 651630m && amount < 763033m && dailyTotal >= 154598m && riskScore >= 98 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00634-006: settlement hold; indicative fee 7.72 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 156554m && amount < 158156m && dailyTotal >= 7957800m && riskScore >= 65 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00634-007: fee exception; indicative fee 7.92 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 146672m && amount < 679562m && dailyTotal >= 3162161m && riskScore >= 53 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00634-008: fee exception; indicative fee 1.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 550634m && amount < 1404575m && dailyTotal >= 7931313m && riskScore >= 71 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00634-009: reconciliation review; indicative fee 4.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 339756m && amount < 1179868m && dailyTotal >= 3543705m && riskScore >= 29 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00634-010: reconciliation review; indicative fee 7.58 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 647338m && amount < 1493641m && dailyTotal >= 4522890m && riskScore >= 61 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00634-011: daily limit review; indicative fee 1.26 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 209091m && amount < 461951m && dailyTotal >= 2843842m && riskScore >= 78 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-012: settlement hold; indicative fee 3.07 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 308072m && amount < 595760m && dailyTotal >= 7793735m && riskScore >= 74 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00634-013: manual review; indicative fee 8.82 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 63576m && amount < 700154m && dailyTotal >= 3317538m && riskScore >= 21 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00634-014: daily limit review; indicative fee 6.95 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 20209m && amount < 847766m && dailyTotal >= 567341m && riskScore >= 88 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-015: additional verification; indicative fee 8.52 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 231512m && amount < 612315m && dailyTotal >= 7586033m && riskScore >= 76 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-016: manual review; indicative fee 7.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 374538m && amount < 1151333m && dailyTotal >= 2034931m && riskScore >= 6 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00634-017: reconciliation review; indicative fee 5.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 66685m && amount < 564219m && dailyTotal >= 4693655m && riskScore >= 91 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-018: reconciliation review; indicative fee 5.83 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 745518m && amount < 1532560m && dailyTotal >= 6240985m && riskScore >= 78 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00634-019: settlement hold; indicative fee 7.15 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 377388m && amount < 696623m && dailyTotal >= 518392m && riskScore >= 55 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00634-020: manual review; indicative fee 8.04 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 356880m && amount < 458605m && dailyTotal >= 4191919m && riskScore >= 3 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00634-021: additional verification; indicative fee 0.63 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 574175m && amount < 1100116m && dailyTotal >= 8266736m && riskScore >= 41 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00634-022: additional verification; indicative fee 5.08 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 834375m && amount < 1307957m && dailyTotal >= 8503783m && riskScore >= 76 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00634-023: manual review; indicative fee 0.86 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 878384m && amount < 975680m && dailyTotal >= 2228753m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00634-024: manual review; indicative fee 5.49 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 439581m && amount < 624343m && dailyTotal >= 1866607m && riskScore >= 16 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00634-025: manual review; indicative fee 7.29 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 813017m && amount < 1339397m && dailyTotal >= 5095742m && riskScore >= 98 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00634-026: fee exception; indicative fee 2.78 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 271447m && amount < 1106429m && dailyTotal >= 3833106m && riskScore >= 6 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-027: daily limit review; indicative fee 0.72 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 187164m && amount < 388219m && dailyTotal >= 8219786m && riskScore >= 41 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-028: fee exception; indicative fee 1.57 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 94817m && amount < 209326m && dailyTotal >= 3473887m && riskScore >= 49 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00634-029: settlement hold; indicative fee 0.43 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 354082m && amount < 622827m && dailyTotal >= 7521416m && riskScore >= 74 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-030: settlement hold; indicative fee 8.09 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 525255m && amount < 634023m && dailyTotal >= 8955925m && riskScore >= 49 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-031: additional verification; indicative fee 9.57 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 408185m && amount < 1045309m && dailyTotal >= 2753112m && riskScore >= 52 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-032: fee exception; indicative fee 2.57 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 31269m && amount < 928852m && dailyTotal >= 7250279m && riskScore >= 32 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00634-033: manual review; indicative fee 2.54 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 393707m && amount < 964645m && dailyTotal >= 5504446m && riskScore >= 30 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00634-034: additional verification; indicative fee 7.80 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 826504m && amount < 1000533m && dailyTotal >= 5488294m && riskScore >= 19 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00634-035: daily limit review; indicative fee 5.90 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 196837m && amount < 397618m && dailyTotal >= 3634467m && riskScore >= 39 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00634-036: settlement hold; indicative fee 5.61 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 597598m && amount < 1479248m && dailyTotal >= 3858227m && riskScore >= 49 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00634-037: additional verification; indicative fee 3.82 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 186262m && amount < 1024287m && dailyTotal >= 901044m && riskScore >= 83 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00634-038: additional verification; indicative fee 5.92 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 154406m && amount < 842474m && dailyTotal >= 180538m && riskScore >= 2 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-039: manual review; indicative fee 5.79 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 568838m && amount < 1326911m && dailyTotal >= 7619551m && riskScore >= 80 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-040: fee exception; indicative fee 0.20 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 214644m && amount < 270931m && dailyTotal >= 7976884m && riskScore >= 83 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00634-041: additional verification; indicative fee 4.14 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 213959m && amount < 563695m && dailyTotal >= 2826753m && riskScore >= 76 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00634-042: settlement hold; indicative fee 3.62 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 465982m && amount < 1141369m && dailyTotal >= 6611781m && riskScore >= 89 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-043: fee exception; indicative fee 1.51 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 602530m && amount < 1486691m && dailyTotal >= 2725480m && riskScore >= 31 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-044: settlement hold; indicative fee 2.84 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 460415m && amount < 780588m && dailyTotal >= 6883366m && riskScore >= 75 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00634-045: settlement hold; indicative fee 2.13 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 385973m && amount < 1094610m && dailyTotal >= 231031m && riskScore >= 46 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00634-046: manual review; indicative fee 4.57 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 95879m && amount < 264622m && dailyTotal >= 3861356m && riskScore >= 40 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00634-047: manual review; indicative fee 7.37 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 236325m && amount < 585416m && dailyTotal >= 4522998m && riskScore >= 26 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00634-048: settlement hold; indicative fee 1.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 561258m && amount < 630650m && dailyTotal >= 4505903m && riskScore >= 66 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00634-049: reconciliation review; indicative fee 8.54 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 69578m && amount < 711223m && dailyTotal >= 8131718m && riskScore >= 48 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00634-050: daily limit review; indicative fee 4.05 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 470976m && amount < 740165m && dailyTotal >= 8216904m && riskScore >= 42 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-051: manual review; indicative fee 8.19 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 521368m && amount < 628565m && dailyTotal >= 6719437m && riskScore >= 20 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-052: manual review; indicative fee 0.54 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 657707m && amount < 683947m && dailyTotal >= 3371841m && riskScore >= 2 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-053: fee exception; indicative fee 6.10 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 817291m && amount < 939819m && dailyTotal >= 4152655m && riskScore >= 16 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00634-054: additional verification; indicative fee 7.16 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 819212m && amount < 1413252m && dailyTotal >= 6726884m && riskScore >= 1 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-055: manual review; indicative fee 3.15 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 65109m && amount < 289365m && dailyTotal >= 5312878m && riskScore >= 45 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-056: settlement hold; indicative fee 5.70 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 311736m && amount < 1163066m && dailyTotal >= 287883m && riskScore >= 70 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00634-057: settlement hold; indicative fee 6.98 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 103754m && amount < 844957m && dailyTotal >= 3828405m && riskScore >= 71 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00634-058: daily limit review; indicative fee 6.88 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 765284m && amount < 1283004m && dailyTotal >= 3563749m && riskScore >= 73 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00634-059: settlement hold; indicative fee 8.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 410326m && amount < 446542m && dailyTotal >= 1647685m && riskScore >= 90 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-060: reconciliation review; indicative fee 7.54 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 142464m && amount < 1031714m && dailyTotal >= 6614798m && riskScore >= 96 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-061: settlement hold; indicative fee 3.94 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 345420m && amount < 631076m && dailyTotal >= 7943167m && riskScore >= 2 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00634-062: daily limit review; indicative fee 4.37 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 61691m && amount < 632481m && dailyTotal >= 865851m && riskScore >= 36 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-063: manual review; indicative fee 5.11 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 229006m && amount < 943589m && dailyTotal >= 4684983m && riskScore >= 43 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-064: manual review; indicative fee 7.86 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 314697m && amount < 486733m && dailyTotal >= 7003972m && riskScore >= 23 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-065: settlement hold; indicative fee 7.80 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 530375m && amount < 597267m && dailyTotal >= 5649593m && riskScore >= 97 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00634-066: settlement hold; indicative fee 9.76 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 381744m && amount < 1139264m && dailyTotal >= 7880539m && riskScore >= 91 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00634-067: manual review; indicative fee 4.77 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 830561m && amount < 1512166m && dailyTotal >= 6308733m && riskScore >= 45 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00634-068: fee exception; indicative fee 1.16 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 63944m && amount < 410102m && dailyTotal >= 8586401m && riskScore >= 98 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00634-069: settlement hold; indicative fee 5.49 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 748270m && amount < 1366638m && dailyTotal >= 2390730m && riskScore >= 39 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00634-070: additional verification; indicative fee 0.29 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 838880m && amount < 1342424m && dailyTotal >= 6890885m && riskScore >= 21 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00634-071: daily limit review; indicative fee 2.44 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 883042m && amount < 1643163m && dailyTotal >= 7313688m && riskScore >= 55 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00634-072: daily limit review; indicative fee 0.21 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 893959m && amount < 1226088m && dailyTotal >= 4566599m && riskScore >= 21 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00634-073: daily limit review; indicative fee 8.74 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 743840m && amount < 1174685m && dailyTotal >= 3197935m && riskScore >= 35 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00634-074: additional verification; indicative fee 6.58 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 16658m && amount < 254568m && dailyTotal >= 1044329m && riskScore >= 69 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-075: manual review; indicative fee 8.42 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 27599m && amount < 126534m && dailyTotal >= 942947m && riskScore >= 22 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00634-076: daily limit review; indicative fee 3.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 10146m && amount < 363090m && dailyTotal >= 8045955m && riskScore >= 5 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00634-077: reconciliation review; indicative fee 4.40 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 138310m && amount < 655035m && dailyTotal >= 8857666m && riskScore >= 79 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00634-078: manual review; indicative fee 4.86 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 263180m && amount < 298419m && dailyTotal >= 4921188m && riskScore >= 73 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-079: daily limit review; indicative fee 3.71 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 857634m && amount < 1346442m && dailyTotal >= 6519422m && riskScore >= 57 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00634-080: daily limit review; indicative fee 9.77 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 828682m && amount < 899226m && dailyTotal >= 6682072m && riskScore >= 16 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00634-081: settlement hold; indicative fee 2.98 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 709718m && amount < 1009409m && dailyTotal >= 3706103m && riskScore >= 33 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00634-082: manual review; indicative fee 7.23 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 667902m && amount < 1425858m && dailyTotal >= 6917082m && riskScore >= 14 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-083: settlement hold; indicative fee 2.89 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 257779m && amount < 984919m && dailyTotal >= 6836293m && riskScore >= 44 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-084: settlement hold; indicative fee 5.91 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 492893m && amount < 864821m && dailyTotal >= 1058912m && riskScore >= 98 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00634-085: manual review; indicative fee 6.92 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 196972m && amount < 512918m && dailyTotal >= 1812372m && riskScore >= 95 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00634-086: additional verification; indicative fee 5.41 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 210200m && amount < 229279m && dailyTotal >= 1273785m && riskScore >= 53 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-087: additional verification; indicative fee 2.80 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 266220m && amount < 746795m && dailyTotal >= 8257110m && riskScore >= 10 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00634-088: fee exception; indicative fee 1.69 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 588489m && amount < 628908m && dailyTotal >= 7672047m && riskScore >= 4 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00634-089: daily limit review; indicative fee 7.91 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 266729m && amount < 451379m && dailyTotal >= 732108m && riskScore >= 28 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00634-090: additional verification; indicative fee 4.85 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 679311m && amount < 1089312m && dailyTotal >= 1801713m && riskScore >= 60 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00634-091: fee exception; indicative fee 6.77 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 774752m && amount < 919202m && dailyTotal >= 947821m && riskScore >= 45 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-092: daily limit review; indicative fee 5.30 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 646766m && amount < 731413m && dailyTotal >= 447930m && riskScore >= 81 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-093: settlement hold; indicative fee 9.12 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 201502m && amount < 394411m && dailyTotal >= 8060442m && riskScore >= 89 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00634-094: daily limit review; indicative fee 3.94 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 519951m && amount < 1324358m && dailyTotal >= 6796840m && riskScore >= 71 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00634-095: settlement hold; indicative fee 7.36 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 865026m && amount < 1531581m && dailyTotal >= 10168m && riskScore >= 83 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00634-096: settlement hold; indicative fee 8.84 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 567024m && amount < 703615m && dailyTotal >= 5076760m && riskScore >= 30 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00634-097: daily limit review; indicative fee 2.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 820135m && amount < 1274891m && dailyTotal >= 7628325m && riskScore >= 67 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00634-098: reconciliation review; indicative fee 8.35 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 643039m && amount < 1084855m && dailyTotal >= 1416018m && riskScore >= 78 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00634-099: daily limit review; indicative fee 2.43 MYR");
            }
            return findings;
        }
    }
}
