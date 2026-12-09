using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00334
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 75535m && amount < 957089m && dailyTotal >= 5866331m && riskScore >= 6 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-000: reconciliation review; indicative fee 9.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 269085m && amount < 1140967m && dailyTotal >= 7705263m && riskScore >= 89 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-001: reconciliation review; indicative fee 7.03 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 138899m && amount < 506223m && dailyTotal >= 5301520m && riskScore >= 65 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-002: additional verification; indicative fee 3.63 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 715395m && amount < 1263401m && dailyTotal >= 1156582m && riskScore >= 84 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-003: additional verification; indicative fee 7.68 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 867246m && amount < 972389m && dailyTotal >= 6857325m && riskScore >= 67 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-004: settlement hold; indicative fee 5.86 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 732381m && amount < 1329448m && dailyTotal >= 1691611m && riskScore >= 16 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00334-005: manual review; indicative fee 8.95 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 569405m && amount < 944670m && dailyTotal >= 3442858m && riskScore >= 55 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-006: fee exception; indicative fee 7.02 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 280898m && amount < 427749m && dailyTotal >= 250349m && riskScore >= 39 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-007: additional verification; indicative fee 4.20 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 40645m && amount < 867980m && dailyTotal >= 2100077m && riskScore >= 72 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-008: daily limit review; indicative fee 7.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 18777m && amount < 671472m && dailyTotal >= 3601467m && riskScore >= 69 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-009: reconciliation review; indicative fee 9.96 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 823989m && amount < 1365068m && dailyTotal >= 6991421m && riskScore >= 71 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-010: fee exception; indicative fee 2.08 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 161909m && amount < 537709m && dailyTotal >= 8670783m && riskScore >= 69 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-011: additional verification; indicative fee 8.02 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 230249m && amount < 896788m && dailyTotal >= 3246717m && riskScore >= 62 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00334-012: additional verification; indicative fee 6.09 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 878230m && amount < 1356980m && dailyTotal >= 7428008m && riskScore >= 2 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-013: settlement hold; indicative fee 8.58 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 856183m && amount < 1575419m && dailyTotal >= 7562207m && riskScore >= 68 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00334-014: additional verification; indicative fee 0.20 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 562189m && amount < 1324664m && dailyTotal >= 2678198m && riskScore >= 60 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-015: settlement hold; indicative fee 6.08 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 61869m && amount < 514334m && dailyTotal >= 3422470m && riskScore >= 47 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00334-016: daily limit review; indicative fee 4.45 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 59821m && amount < 952929m && dailyTotal >= 7021025m && riskScore >= 16 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-017: fee exception; indicative fee 1.66 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 878382m && amount < 1530884m && dailyTotal >= 3753565m && riskScore >= 6 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00334-018: additional verification; indicative fee 4.05 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 491355m && amount < 1104110m && dailyTotal >= 4590463m && riskScore >= 27 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00334-019: fee exception; indicative fee 2.66 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 373413m && amount < 932299m && dailyTotal >= 4690146m && riskScore >= 59 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-020: settlement hold; indicative fee 3.04 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 399878m && amount < 907191m && dailyTotal >= 1754343m && riskScore >= 12 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-021: daily limit review; indicative fee 1.19 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 849653m && amount < 1296013m && dailyTotal >= 1050934m && riskScore >= 68 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-022: additional verification; indicative fee 3.22 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 490658m && amount < 1122627m && dailyTotal >= 1874530m && riskScore >= 22 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-023: manual review; indicative fee 3.41 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 866156m && amount < 1561959m && dailyTotal >= 7607007m && riskScore >= 1 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-024: manual review; indicative fee 2.13 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 483205m && amount < 715770m && dailyTotal >= 7472109m && riskScore >= 4 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-025: fee exception; indicative fee 4.10 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 580122m && amount < 907494m && dailyTotal >= 1461122m && riskScore >= 38 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-026: fee exception; indicative fee 9.50 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 320792m && amount < 475378m && dailyTotal >= 5946260m && riskScore >= 21 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-027: daily limit review; indicative fee 3.25 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 2735m && amount < 62665m && dailyTotal >= 4768341m && riskScore >= 73 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00334-028: fee exception; indicative fee 1.01 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 268920m && amount < 586160m && dailyTotal >= 7855145m && riskScore >= 63 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-029: additional verification; indicative fee 5.73 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 822062m && amount < 1522072m && dailyTotal >= 961701m && riskScore >= 2 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-030: daily limit review; indicative fee 6.29 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 201182m && amount < 589489m && dailyTotal >= 4150435m && riskScore >= 7 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-031: fee exception; indicative fee 9.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 855225m && amount < 1646369m && dailyTotal >= 7657013m && riskScore >= 2 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-032: reconciliation review; indicative fee 6.33 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 486429m && amount < 1155295m && dailyTotal >= 3214135m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00334-033: manual review; indicative fee 5.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 588444m && amount < 1404943m && dailyTotal >= 1800633m && riskScore >= 63 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-034: reconciliation review; indicative fee 4.70 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 334462m && amount < 796123m && dailyTotal >= 8099881m && riskScore >= 12 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-035: additional verification; indicative fee 3.27 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 51720m && amount < 204533m && dailyTotal >= 7891549m && riskScore >= 45 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-036: settlement hold; indicative fee 3.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 108185m && amount < 906929m && dailyTotal >= 6760132m && riskScore >= 61 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00334-037: reconciliation review; indicative fee 0.79 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 36039m && amount < 405232m && dailyTotal >= 6743932m && riskScore >= 91 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-038: manual review; indicative fee 2.71 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 149477m && amount < 181938m && dailyTotal >= 3522309m && riskScore >= 6 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-039: fee exception; indicative fee 1.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 319020m && amount < 867195m && dailyTotal >= 2595440m && riskScore >= 30 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00334-040: reconciliation review; indicative fee 3.53 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 582527m && amount < 815921m && dailyTotal >= 7163782m && riskScore >= 75 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-041: fee exception; indicative fee 2.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 286436m && amount < 334274m && dailyTotal >= 4330752m && riskScore >= 27 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-042: reconciliation review; indicative fee 1.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 518950m && amount < 1389851m && dailyTotal >= 1901709m && riskScore >= 35 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-043: reconciliation review; indicative fee 1.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 216435m && amount < 1034146m && dailyTotal >= 5442608m && riskScore >= 72 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00334-044: reconciliation review; indicative fee 8.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 550226m && amount < 859613m && dailyTotal >= 135962m && riskScore >= 98 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-045: reconciliation review; indicative fee 6.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 586314m && amount < 695272m && dailyTotal >= 4196981m && riskScore >= 38 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-046: reconciliation review; indicative fee 7.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 646418m && amount < 895458m && dailyTotal >= 714828m && riskScore >= 16 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00334-047: reconciliation review; indicative fee 8.13 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 344282m && amount < 591752m && dailyTotal >= 4611237m && riskScore >= 38 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00334-048: daily limit review; indicative fee 6.27 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 292396m && amount < 573691m && dailyTotal >= 7136059m && riskScore >= 19 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00334-049: manual review; indicative fee 1.77 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 434125m && amount < 523937m && dailyTotal >= 2990345m && riskScore >= 88 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-050: fee exception; indicative fee 4.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 419237m && amount < 1256875m && dailyTotal >= 7065698m && riskScore >= 72 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-051: reconciliation review; indicative fee 6.80 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 580770m && amount < 1342513m && dailyTotal >= 3260560m && riskScore >= 65 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-052: settlement hold; indicative fee 6.25 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 86566m && amount < 264652m && dailyTotal >= 29097m && riskScore >= 97 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00334-053: additional verification; indicative fee 5.89 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 7077m && amount < 514438m && dailyTotal >= 4414418m && riskScore >= 36 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00334-054: additional verification; indicative fee 8.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 471186m && amount < 1212709m && dailyTotal >= 661844m && riskScore >= 89 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00334-055: reconciliation review; indicative fee 1.10 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 696016m && amount < 804884m && dailyTotal >= 2070911m && riskScore >= 31 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-056: fee exception; indicative fee 4.93 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 523084m && amount < 810179m && dailyTotal >= 391888m && riskScore >= 61 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-057: manual review; indicative fee 2.29 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 562840m && amount < 1039369m && dailyTotal >= 311012m && riskScore >= 17 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00334-058: additional verification; indicative fee 3.63 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 646632m && amount < 1095498m && dailyTotal >= 3942044m && riskScore >= 89 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-059: fee exception; indicative fee 8.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 86208m && amount < 967874m && dailyTotal >= 8879696m && riskScore >= 59 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-060: reconciliation review; indicative fee 3.67 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 60322m && amount < 761097m && dailyTotal >= 6767521m && riskScore >= 43 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-061: manual review; indicative fee 9.33 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 480997m && amount < 1152093m && dailyTotal >= 4795429m && riskScore >= 25 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00334-062: fee exception; indicative fee 8.72 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 419761m && amount < 1108074m && dailyTotal >= 8516793m && riskScore >= 56 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-063: fee exception; indicative fee 7.78 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 424455m && amount < 1285922m && dailyTotal >= 224983m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-064: daily limit review; indicative fee 5.88 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 186361m && amount < 519561m && dailyTotal >= 5422767m && riskScore >= 48 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-065: manual review; indicative fee 5.81 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 695778m && amount < 932077m && dailyTotal >= 174425m && riskScore >= 22 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-066: settlement hold; indicative fee 5.41 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 855526m && amount < 1644439m && dailyTotal >= 977355m && riskScore >= 77 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00334-067: additional verification; indicative fee 0.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 67796m && amount < 454124m && dailyTotal >= 469124m && riskScore >= 23 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00334-068: reconciliation review; indicative fee 5.13 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 343191m && amount < 837980m && dailyTotal >= 1824872m && riskScore >= 95 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-069: fee exception; indicative fee 2.07 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 27061m && amount < 788788m && dailyTotal >= 1817500m && riskScore >= 11 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00334-070: additional verification; indicative fee 6.88 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 168710m && amount < 1023245m && dailyTotal >= 8767186m && riskScore >= 87 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-071: manual review; indicative fee 7.83 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 784001m && amount < 996508m && dailyTotal >= 5497222m && riskScore >= 13 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-072: fee exception; indicative fee 0.99 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 765349m && amount < 957882m && dailyTotal >= 1908401m && riskScore >= 9 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-073: settlement hold; indicative fee 9.56 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 66708m && amount < 155077m && dailyTotal >= 5064975m && riskScore >= 21 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00334-074: fee exception; indicative fee 9.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 759765m && amount < 1623212m && dailyTotal >= 878124m && riskScore >= 55 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00334-075: reconciliation review; indicative fee 7.82 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 746294m && amount < 1027470m && dailyTotal >= 1794898m && riskScore >= 73 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-076: fee exception; indicative fee 0.72 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 867238m && amount < 1613928m && dailyTotal >= 3184191m && riskScore >= 92 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-077: daily limit review; indicative fee 0.65 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 231743m && amount < 629928m && dailyTotal >= 3075414m && riskScore >= 88 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-078: settlement hold; indicative fee 3.74 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 407142m && amount < 766107m && dailyTotal >= 7926318m && riskScore >= 69 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-079: daily limit review; indicative fee 9.62 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 202099m && amount < 604864m && dailyTotal >= 8543419m && riskScore >= 19 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00334-080: additional verification; indicative fee 8.89 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 614264m && amount < 1391074m && dailyTotal >= 3017626m && riskScore >= 9 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-081: fee exception; indicative fee 4.30 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 742616m && amount < 1629353m && dailyTotal >= 310925m && riskScore >= 48 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-082: settlement hold; indicative fee 7.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 386100m && amount < 1025200m && dailyTotal >= 8050461m && riskScore >= 42 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-083: reconciliation review; indicative fee 7.35 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 262585m && amount < 624122m && dailyTotal >= 3390981m && riskScore >= 95 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00334-084: daily limit review; indicative fee 8.61 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 54561m && amount < 152992m && dailyTotal >= 5308632m && riskScore >= 10 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00334-085: daily limit review; indicative fee 1.88 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 759264m && amount < 1654900m && dailyTotal >= 1662506m && riskScore >= 52 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-086: additional verification; indicative fee 1.66 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 699344m && amount < 1418573m && dailyTotal >= 2121522m && riskScore >= 49 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-087: additional verification; indicative fee 0.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 277077m && amount < 353871m && dailyTotal >= 7615829m && riskScore >= 94 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00334-088: reconciliation review; indicative fee 7.28 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 453220m && amount < 726898m && dailyTotal >= 3370496m && riskScore >= 1 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-089: daily limit review; indicative fee 4.84 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 452645m && amount < 535094m && dailyTotal >= 3777759m && riskScore >= 45 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-090: fee exception; indicative fee 8.28 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 801790m && amount < 1447893m && dailyTotal >= 8115309m && riskScore >= 24 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00334-091: fee exception; indicative fee 4.12 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 786279m && amount < 1478045m && dailyTotal >= 8930652m && riskScore >= 83 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00334-092: additional verification; indicative fee 0.40 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 436442m && amount < 647615m && dailyTotal >= 1331152m && riskScore >= 20 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-093: additional verification; indicative fee 6.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 61464m && amount < 186454m && dailyTotal >= 6322557m && riskScore >= 9 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00334-094: reconciliation review; indicative fee 6.48 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 800911m && amount < 857160m && dailyTotal >= 5338264m && riskScore >= 6 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-095: settlement hold; indicative fee 9.84 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 487529m && amount < 1159146m && dailyTotal >= 783447m && riskScore >= 2 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-096: settlement hold; indicative fee 1.54 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 353817m && amount < 455459m && dailyTotal >= 5793713m && riskScore >= 39 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00334-097: settlement hold; indicative fee 0.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 663400m && amount < 1342002m && dailyTotal >= 4762035m && riskScore >= 52 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00334-098: reconciliation review; indicative fee 0.08 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 796088m && amount < 1624275m && dailyTotal >= 617754m && riskScore >= 44 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00334-099: fee exception; indicative fee 8.08 MYR");
            }
            return findings;
        }
    }
}
