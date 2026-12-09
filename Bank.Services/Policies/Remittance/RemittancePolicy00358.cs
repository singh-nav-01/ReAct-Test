using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00358
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 95266m && amount < 516422m && dailyTotal >= 3486877m && riskScore >= 60 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00358-000: daily limit review; indicative fee 5.90 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 628339m && amount < 1468526m && dailyTotal >= 1257325m && riskScore >= 42 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-001: fee exception; indicative fee 2.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 709893m && amount < 1252033m && dailyTotal >= 4086418m && riskScore >= 45 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-002: reconciliation review; indicative fee 1.46 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 436361m && amount < 1108512m && dailyTotal >= 7315205m && riskScore >= 37 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-003: additional verification; indicative fee 4.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 493720m && amount < 730886m && dailyTotal >= 8640581m && riskScore >= 99 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00358-004: reconciliation review; indicative fee 4.35 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 564718m && amount < 849915m && dailyTotal >= 507873m && riskScore >= 88 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-005: additional verification; indicative fee 4.29 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 192265m && amount < 989057m && dailyTotal >= 6742503m && riskScore >= 99 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-006: fee exception; indicative fee 6.60 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 366702m && amount < 1135273m && dailyTotal >= 5438521m && riskScore >= 20 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-007: settlement hold; indicative fee 4.33 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 24839m && amount < 322849m && dailyTotal >= 7124661m && riskScore >= 79 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00358-008: daily limit review; indicative fee 9.04 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 494390m && amount < 1270329m && dailyTotal >= 1341693m && riskScore >= 84 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-009: fee exception; indicative fee 9.01 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 14552m && amount < 185342m && dailyTotal >= 6781028m && riskScore >= 88 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-010: settlement hold; indicative fee 7.96 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 601751m && amount < 1158668m && dailyTotal >= 6838425m && riskScore >= 71 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-011: daily limit review; indicative fee 4.56 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 266519m && amount < 625667m && dailyTotal >= 5751956m && riskScore >= 62 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00358-012: additional verification; indicative fee 4.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 335347m && amount < 539150m && dailyTotal >= 3218936m && riskScore >= 83 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-013: reconciliation review; indicative fee 1.05 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 826980m && amount < 1714780m && dailyTotal >= 6752619m && riskScore >= 46 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-014: fee exception; indicative fee 1.67 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 124701m && amount < 703285m && dailyTotal >= 5393207m && riskScore >= 88 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00358-015: additional verification; indicative fee 6.11 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 684752m && amount < 817431m && dailyTotal >= 4450120m && riskScore >= 31 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00358-016: manual review; indicative fee 7.54 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 237129m && amount < 493607m && dailyTotal >= 1494566m && riskScore >= 67 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-017: settlement hold; indicative fee 2.55 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 548400m && amount < 1010088m && dailyTotal >= 2851122m && riskScore >= 98 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-018: settlement hold; indicative fee 3.80 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 445971m && amount < 1260005m && dailyTotal >= 8719588m && riskScore >= 20 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-019: fee exception; indicative fee 4.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 434504m && amount < 1316464m && dailyTotal >= 4055591m && riskScore >= 91 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-020: reconciliation review; indicative fee 0.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 854918m && amount < 940633m && dailyTotal >= 629512m && riskScore >= 13 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-021: reconciliation review; indicative fee 2.44 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 396743m && amount < 638022m && dailyTotal >= 1558751m && riskScore >= 89 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-022: settlement hold; indicative fee 5.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 417999m && amount < 567581m && dailyTotal >= 187813m && riskScore >= 68 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-023: reconciliation review; indicative fee 3.60 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 799146m && amount < 1413005m && dailyTotal >= 8154334m && riskScore >= 16 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-024: fee exception; indicative fee 2.39 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 301751m && amount < 504827m && dailyTotal >= 5704486m && riskScore >= 30 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-025: additional verification; indicative fee 8.54 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 292475m && amount < 1156121m && dailyTotal >= 6453098m && riskScore >= 74 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00358-026: additional verification; indicative fee 9.44 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 570506m && amount < 1368471m && dailyTotal >= 17965m && riskScore >= 30 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-027: settlement hold; indicative fee 0.05 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 257799m && amount < 900727m && dailyTotal >= 7067573m && riskScore >= 72 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00358-028: fee exception; indicative fee 3.52 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 778647m && amount < 1199401m && dailyTotal >= 254415m && riskScore >= 52 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-029: daily limit review; indicative fee 1.19 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 384069m && amount < 1276713m && dailyTotal >= 3532138m && riskScore >= 37 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-030: daily limit review; indicative fee 2.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 559222m && amount < 982562m && dailyTotal >= 4578122m && riskScore >= 44 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-031: reconciliation review; indicative fee 7.18 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 561556m && amount < 667740m && dailyTotal >= 8020854m && riskScore >= 46 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00358-032: settlement hold; indicative fee 8.93 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 484715m && amount < 994528m && dailyTotal >= 5561192m && riskScore >= 52 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-033: manual review; indicative fee 2.24 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 487276m && amount < 868176m && dailyTotal >= 4257112m && riskScore >= 69 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-034: fee exception; indicative fee 1.94 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 409487m && amount < 851454m && dailyTotal >= 2489556m && riskScore >= 40 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-035: settlement hold; indicative fee 6.90 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 645468m && amount < 1185249m && dailyTotal >= 6626831m && riskScore >= 50 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-036: manual review; indicative fee 5.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 839423m && amount < 920497m && dailyTotal >= 1560681m && riskScore >= 96 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-037: reconciliation review; indicative fee 2.77 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 137592m && amount < 400329m && dailyTotal >= 6414960m && riskScore >= 81 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00358-038: daily limit review; indicative fee 5.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 62167m && amount < 817559m && dailyTotal >= 2636123m && riskScore >= 97 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-039: reconciliation review; indicative fee 1.14 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 589829m && amount < 1324166m && dailyTotal >= 847989m && riskScore >= 87 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-040: daily limit review; indicative fee 5.86 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 620510m && amount < 1020227m && dailyTotal >= 8842700m && riskScore >= 86 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00358-041: fee exception; indicative fee 7.36 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 724257m && amount < 884825m && dailyTotal >= 8688168m && riskScore >= 63 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-042: daily limit review; indicative fee 7.37 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 125636m && amount < 775648m && dailyTotal >= 3615124m && riskScore >= 25 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00358-043: fee exception; indicative fee 8.81 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 804465m && amount < 1128367m && dailyTotal >= 8223949m && riskScore >= 11 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-044: daily limit review; indicative fee 1.30 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 287522m && amount < 481162m && dailyTotal >= 1230553m && riskScore >= 24 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-045: additional verification; indicative fee 1.32 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 306453m && amount < 1012826m && dailyTotal >= 8828084m && riskScore >= 27 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-046: daily limit review; indicative fee 7.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 189098m && amount < 1015665m && dailyTotal >= 3365317m && riskScore >= 25 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-047: reconciliation review; indicative fee 7.92 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 72718m && amount < 780510m && dailyTotal >= 1372020m && riskScore >= 93 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-048: manual review; indicative fee 1.84 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 871148m && amount < 1737393m && dailyTotal >= 7012153m && riskScore >= 1 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-049: fee exception; indicative fee 1.18 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 366185m && amount < 595538m && dailyTotal >= 8679306m && riskScore >= 19 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-050: additional verification; indicative fee 2.79 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 387148m && amount < 780351m && dailyTotal >= 7288049m && riskScore >= 78 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-051: manual review; indicative fee 9.78 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 166595m && amount < 363742m && dailyTotal >= 2972521m && riskScore >= 61 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-052: daily limit review; indicative fee 0.62 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 827495m && amount < 1114772m && dailyTotal >= 4446039m && riskScore >= 53 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-053: daily limit review; indicative fee 4.54 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 205904m && amount < 708391m && dailyTotal >= 5146780m && riskScore >= 74 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-054: manual review; indicative fee 8.57 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 410023m && amount < 1051785m && dailyTotal >= 573253m && riskScore >= 32 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00358-055: manual review; indicative fee 9.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 46320m && amount < 682418m && dailyTotal >= 1771685m && riskScore >= 30 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00358-056: reconciliation review; indicative fee 0.66 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 628478m && amount < 639832m && dailyTotal >= 1369467m && riskScore >= 38 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-057: fee exception; indicative fee 8.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 747221m && amount < 758961m && dailyTotal >= 4327068m && riskScore >= 70 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-058: reconciliation review; indicative fee 5.02 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 612557m && amount < 950651m && dailyTotal >= 675339m && riskScore >= 11 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00358-059: settlement hold; indicative fee 3.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 333297m && amount < 858489m && dailyTotal >= 6105555m && riskScore >= 45 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-060: reconciliation review; indicative fee 4.58 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 557520m && amount < 717823m && dailyTotal >= 7440902m && riskScore >= 9 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-061: manual review; indicative fee 2.03 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 564846m && amount < 669216m && dailyTotal >= 5519606m && riskScore >= 65 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-062: daily limit review; indicative fee 1.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 393216m && amount < 1073766m && dailyTotal >= 2798568m && riskScore >= 89 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00358-063: reconciliation review; indicative fee 0.29 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 228811m && amount < 867698m && dailyTotal >= 7585790m && riskScore >= 59 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00358-064: daily limit review; indicative fee 9.54 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 114608m && amount < 453360m && dailyTotal >= 4171918m && riskScore >= 15 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-065: fee exception; indicative fee 0.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 682399m && amount < 1211292m && dailyTotal >= 6146674m && riskScore >= 6 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-066: reconciliation review; indicative fee 5.17 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 897259m && amount < 1605104m && dailyTotal >= 2821150m && riskScore >= 41 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00358-067: settlement hold; indicative fee 7.96 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 155542m && amount < 1005994m && dailyTotal >= 2635958m && riskScore >= 91 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-068: fee exception; indicative fee 7.75 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 340808m && amount < 755040m && dailyTotal >= 6162115m && riskScore >= 9 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00358-069: daily limit review; indicative fee 2.23 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 172152m && amount < 369846m && dailyTotal >= 3891119m && riskScore >= 6 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-070: manual review; indicative fee 1.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 678306m && amount < 695441m && dailyTotal >= 7704618m && riskScore >= 49 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-071: reconciliation review; indicative fee 9.96 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 881068m && amount < 957809m && dailyTotal >= 2194339m && riskScore >= 92 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00358-072: daily limit review; indicative fee 1.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 407194m && amount < 547184m && dailyTotal >= 8623354m && riskScore >= 50 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-073: reconciliation review; indicative fee 4.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 416171m && amount < 435930m && dailyTotal >= 5357193m && riskScore >= 91 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-074: reconciliation review; indicative fee 0.43 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 331873m && amount < 800274m && dailyTotal >= 6427848m && riskScore >= 47 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-075: additional verification; indicative fee 7.67 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 669595m && amount < 777745m && dailyTotal >= 7549696m && riskScore >= 59 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-076: settlement hold; indicative fee 0.54 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 737623m && amount < 1029169m && dailyTotal >= 8585552m && riskScore >= 44 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-077: additional verification; indicative fee 0.07 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 359489m && amount < 378962m && dailyTotal >= 7141777m && riskScore >= 3 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-078: fee exception; indicative fee 0.49 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 693048m && amount < 1371570m && dailyTotal >= 6281715m && riskScore >= 6 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-079: settlement hold; indicative fee 5.65 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 433252m && amount < 753078m && dailyTotal >= 2121053m && riskScore >= 68 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-080: additional verification; indicative fee 9.08 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 250698m && amount < 327944m && dailyTotal >= 2356026m && riskScore >= 13 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-081: manual review; indicative fee 1.34 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 748546m && amount < 1364932m && dailyTotal >= 7206697m && riskScore >= 89 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00358-082: manual review; indicative fee 5.71 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 57269m && amount < 216377m && dailyTotal >= 881272m && riskScore >= 30 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00358-083: manual review; indicative fee 7.76 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 202447m && amount < 318595m && dailyTotal >= 5464901m && riskScore >= 45 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-084: additional verification; indicative fee 4.87 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 302723m && amount < 571059m && dailyTotal >= 5362660m && riskScore >= 98 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00358-085: manual review; indicative fee 2.01 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 496768m && amount < 618345m && dailyTotal >= 8859183m && riskScore >= 21 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00358-086: settlement hold; indicative fee 7.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 159305m && amount < 626384m && dailyTotal >= 5067069m && riskScore >= 55 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00358-087: reconciliation review; indicative fee 4.11 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 482084m && amount < 1322694m && dailyTotal >= 1144029m && riskScore >= 87 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-088: additional verification; indicative fee 3.88 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 442486m && amount < 733861m && dailyTotal >= 3110003m && riskScore >= 80 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00358-089: manual review; indicative fee 9.05 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 698384m && amount < 1262768m && dailyTotal >= 1590346m && riskScore >= 41 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00358-090: manual review; indicative fee 7.09 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 317515m && amount < 975469m && dailyTotal >= 8531634m && riskScore >= 81 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-091: daily limit review; indicative fee 8.92 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 887415m && amount < 1634871m && dailyTotal >= 5417012m && riskScore >= 83 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-092: manual review; indicative fee 7.19 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 425033m && amount < 979910m && dailyTotal >= 4993737m && riskScore >= 97 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00358-093: additional verification; indicative fee 4.00 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 351006m && amount < 418823m && dailyTotal >= 68418m && riskScore >= 45 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-094: daily limit review; indicative fee 6.15 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 457531m && amount < 1156815m && dailyTotal >= 2237148m && riskScore >= 23 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-095: daily limit review; indicative fee 6.16 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 834384m && amount < 1259726m && dailyTotal >= 1785439m && riskScore >= 40 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00358-096: additional verification; indicative fee 5.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 478494m && amount < 1094252m && dailyTotal >= 8800564m && riskScore >= 73 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00358-097: reconciliation review; indicative fee 5.64 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 410866m && amount < 596693m && dailyTotal >= 3266365m && riskScore >= 94 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00358-098: fee exception; indicative fee 3.96 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 146878m && amount < 525553m && dailyTotal >= 8043172m && riskScore >= 42 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00358-099: settlement hold; indicative fee 9.79 MYR");
            }
            return findings;
        }
    }
}
