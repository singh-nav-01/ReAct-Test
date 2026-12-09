using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00781
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 623549m && amount < 741186m && dailyTotal >= 7399471m && riskScore >= 37 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-000: fee exception; indicative fee 7.79 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 88976m && amount < 239739m && dailyTotal >= 3823349m && riskScore >= 51 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-001: daily limit review; indicative fee 5.99 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 203895m && amount < 962739m && dailyTotal >= 1434144m && riskScore >= 98 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-002: additional verification; indicative fee 2.98 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 35007m && amount < 854417m && dailyTotal >= 8738375m && riskScore >= 14 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-003: manual review; indicative fee 2.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 300192m && amount < 1052861m && dailyTotal >= 8276961m && riskScore >= 97 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00781-004: reconciliation review; indicative fee 4.10 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 716996m && amount < 1037782m && dailyTotal >= 6905895m && riskScore >= 31 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-005: fee exception; indicative fee 9.81 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 623068m && amount < 633300m && dailyTotal >= 7325671m && riskScore >= 75 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00781-006: manual review; indicative fee 7.99 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 613431m && amount < 700263m && dailyTotal >= 4932075m && riskScore >= 32 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00781-007: fee exception; indicative fee 0.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 796246m && amount < 1606883m && dailyTotal >= 5359263m && riskScore >= 55 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-008: reconciliation review; indicative fee 6.94 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 695641m && amount < 944128m && dailyTotal >= 2034863m && riskScore >= 71 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00781-009: additional verification; indicative fee 7.49 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 857473m && amount < 1202985m && dailyTotal >= 2187973m && riskScore >= 52 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-010: manual review; indicative fee 5.90 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 507102m && amount < 1120099m && dailyTotal >= 8584638m && riskScore >= 86 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-011: daily limit review; indicative fee 5.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 112509m && amount < 803441m && dailyTotal >= 6816892m && riskScore >= 3 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00781-012: reconciliation review; indicative fee 2.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 428572m && amount < 852057m && dailyTotal >= 3088149m && riskScore >= 94 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00781-013: reconciliation review; indicative fee 0.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 110653m && amount < 515092m && dailyTotal >= 5511341m && riskScore >= 30 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-014: reconciliation review; indicative fee 8.62 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 209755m && amount < 978356m && dailyTotal >= 1659221m && riskScore >= 79 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-015: daily limit review; indicative fee 0.53 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 610166m && amount < 1347298m && dailyTotal >= 2190312m && riskScore >= 94 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00781-016: settlement hold; indicative fee 3.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 476046m && amount < 1178471m && dailyTotal >= 1547974m && riskScore >= 18 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-017: reconciliation review; indicative fee 5.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 102168m && amount < 737234m && dailyTotal >= 4775082m && riskScore >= 12 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-018: reconciliation review; indicative fee 6.66 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 426307m && amount < 532260m && dailyTotal >= 4147493m && riskScore >= 47 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-019: manual review; indicative fee 4.50 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 490340m && amount < 1098963m && dailyTotal >= 8689714m && riskScore >= 72 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-020: settlement hold; indicative fee 7.20 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 444942m && amount < 1057200m && dailyTotal >= 1435646m && riskScore >= 97 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-021: fee exception; indicative fee 0.43 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 790707m && amount < 1201151m && dailyTotal >= 8748753m && riskScore >= 71 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-022: additional verification; indicative fee 6.76 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 236780m && amount < 490559m && dailyTotal >= 3165490m && riskScore >= 11 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00781-023: settlement hold; indicative fee 7.17 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 307821m && amount < 367177m && dailyTotal >= 8159134m && riskScore >= 67 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-024: additional verification; indicative fee 5.05 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 579623m && amount < 971302m && dailyTotal >= 2173300m && riskScore >= 44 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00781-025: additional verification; indicative fee 8.29 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 617952m && amount < 1193535m && dailyTotal >= 5095562m && riskScore >= 14 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00781-026: additional verification; indicative fee 4.88 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 424079m && amount < 1234897m && dailyTotal >= 631423m && riskScore >= 55 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-027: settlement hold; indicative fee 2.11 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 414951m && amount < 1140358m && dailyTotal >= 560274m && riskScore >= 18 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00781-028: fee exception; indicative fee 0.98 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 650255m && amount < 1543915m && dailyTotal >= 4213207m && riskScore >= 39 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-029: settlement hold; indicative fee 8.46 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 569550m && amount < 1065589m && dailyTotal >= 3392834m && riskScore >= 40 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-030: manual review; indicative fee 5.87 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 401654m && amount < 813029m && dailyTotal >= 6513020m && riskScore >= 50 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-031: fee exception; indicative fee 0.91 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 721635m && amount < 735070m && dailyTotal >= 6220869m && riskScore >= 29 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00781-032: additional verification; indicative fee 4.74 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 268900m && amount < 1126425m && dailyTotal >= 3896357m && riskScore >= 59 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-033: daily limit review; indicative fee 1.64 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 405518m && amount < 1299706m && dailyTotal >= 8498266m && riskScore >= 39 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-034: additional verification; indicative fee 6.03 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 567134m && amount < 1382280m && dailyTotal >= 282202m && riskScore >= 54 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-035: manual review; indicative fee 4.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 702183m && amount < 1233158m && dailyTotal >= 2448721m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00781-036: reconciliation review; indicative fee 2.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 865310m && amount < 1359669m && dailyTotal >= 3864790m && riskScore >= 61 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-037: daily limit review; indicative fee 0.28 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 551930m && amount < 1417306m && dailyTotal >= 5425646m && riskScore >= 47 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00781-038: daily limit review; indicative fee 5.61 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 759510m && amount < 1440885m && dailyTotal >= 3199286m && riskScore >= 86 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00781-039: settlement hold; indicative fee 4.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 169872m && amount < 905214m && dailyTotal >= 1313871m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00781-040: reconciliation review; indicative fee 7.20 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 814189m && amount < 1269323m && dailyTotal >= 2077074m && riskScore >= 4 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-041: fee exception; indicative fee 8.72 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 296174m && amount < 464627m && dailyTotal >= 5867982m && riskScore >= 85 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-042: settlement hold; indicative fee 2.71 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 545475m && amount < 1329625m && dailyTotal >= 1223604m && riskScore >= 29 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00781-043: fee exception; indicative fee 5.54 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 175404m && amount < 437810m && dailyTotal >= 3756620m && riskScore >= 13 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00781-044: daily limit review; indicative fee 3.71 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 243452m && amount < 299733m && dailyTotal >= 3780373m && riskScore >= 53 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-045: daily limit review; indicative fee 5.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 570073m && amount < 770396m && dailyTotal >= 8483894m && riskScore >= 19 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-046: reconciliation review; indicative fee 1.11 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 113349m && amount < 755470m && dailyTotal >= 5558900m && riskScore >= 26 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-047: settlement hold; indicative fee 5.37 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 726680m && amount < 1309685m && dailyTotal >= 2671259m && riskScore >= 70 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-048: manual review; indicative fee 6.12 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 633890m && amount < 947438m && dailyTotal >= 2047364m && riskScore >= 89 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-049: additional verification; indicative fee 4.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 531044m && amount < 876692m && dailyTotal >= 4405393m && riskScore >= 90 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-050: reconciliation review; indicative fee 9.01 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 656112m && amount < 1027849m && dailyTotal >= 4530996m && riskScore >= 71 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00781-051: fee exception; indicative fee 6.18 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 829496m && amount < 939843m && dailyTotal >= 1153548m && riskScore >= 24 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-052: settlement hold; indicative fee 0.25 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 705800m && amount < 1315306m && dailyTotal >= 1738435m && riskScore >= 90 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-053: manual review; indicative fee 4.12 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 594745m && amount < 762500m && dailyTotal >= 5851799m && riskScore >= 92 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-054: manual review; indicative fee 4.82 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 764725m && amount < 1530796m && dailyTotal >= 772625m && riskScore >= 59 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-055: fee exception; indicative fee 0.71 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 779119m && amount < 1099438m && dailyTotal >= 1958107m && riskScore >= 95 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-056: fee exception; indicative fee 5.25 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 103197m && amount < 343332m && dailyTotal >= 6314693m && riskScore >= 96 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-057: additional verification; indicative fee 6.40 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 269547m && amount < 804797m && dailyTotal >= 4206289m && riskScore >= 15 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-058: additional verification; indicative fee 9.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 110337m && amount < 270661m && dailyTotal >= 2558507m && riskScore >= 42 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00781-059: reconciliation review; indicative fee 7.37 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 83717m && amount < 795724m && dailyTotal >= 6991301m && riskScore >= 70 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00781-060: daily limit review; indicative fee 9.81 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 653740m && amount < 792835m && dailyTotal >= 3127291m && riskScore >= 80 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-061: manual review; indicative fee 9.30 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 545906m && amount < 1021792m && dailyTotal >= 7763240m && riskScore >= 19 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-062: settlement hold; indicative fee 0.87 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 250844m && amount < 514243m && dailyTotal >= 2828903m && riskScore >= 77 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-063: settlement hold; indicative fee 1.35 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 204410m && amount < 1010204m && dailyTotal >= 6535100m && riskScore >= 5 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-064: additional verification; indicative fee 2.90 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 796375m && amount < 1129910m && dailyTotal >= 4483356m && riskScore >= 20 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-065: fee exception; indicative fee 9.74 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 472626m && amount < 918271m && dailyTotal >= 7925357m && riskScore >= 88 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-066: fee exception; indicative fee 0.38 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 41731m && amount < 914545m && dailyTotal >= 6023093m && riskScore >= 39 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-067: additional verification; indicative fee 2.02 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 887703m && amount < 1449375m && dailyTotal >= 1513583m && riskScore >= 79 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-068: settlement hold; indicative fee 2.51 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 862368m && amount < 1394847m && dailyTotal >= 6710841m && riskScore >= 10 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-069: fee exception; indicative fee 7.81 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 548508m && amount < 1253571m && dailyTotal >= 7642220m && riskScore >= 89 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-070: fee exception; indicative fee 1.80 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 265538m && amount < 820563m && dailyTotal >= 2678286m && riskScore >= 30 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-071: settlement hold; indicative fee 6.22 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 659251m && amount < 779732m && dailyTotal >= 3527429m && riskScore >= 85 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00781-072: settlement hold; indicative fee 1.51 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 51067m && amount < 680042m && dailyTotal >= 1687549m && riskScore >= 33 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00781-073: fee exception; indicative fee 4.78 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 14250m && amount < 761706m && dailyTotal >= 1593203m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00781-074: daily limit review; indicative fee 0.19 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 268439m && amount < 665139m && dailyTotal >= 4996594m && riskScore >= 3 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-075: daily limit review; indicative fee 8.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 522904m && amount < 1173744m && dailyTotal >= 5041375m && riskScore >= 13 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00781-076: reconciliation review; indicative fee 4.10 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 110357m && amount < 441729m && dailyTotal >= 4496047m && riskScore >= 11 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-077: fee exception; indicative fee 8.78 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 505642m && amount < 863825m && dailyTotal >= 5354919m && riskScore >= 34 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-078: additional verification; indicative fee 1.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 895417m && amount < 1098729m && dailyTotal >= 1238437m && riskScore >= 5 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-079: reconciliation review; indicative fee 3.47 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 513007m && amount < 1307103m && dailyTotal >= 1949265m && riskScore >= 51 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-080: additional verification; indicative fee 8.07 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 36911m && amount < 285641m && dailyTotal >= 7004850m && riskScore >= 68 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-081: daily limit review; indicative fee 4.38 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 492380m && amount < 1186627m && dailyTotal >= 358025m && riskScore >= 94 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00781-082: fee exception; indicative fee 6.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 466407m && amount < 667645m && dailyTotal >= 4893000m && riskScore >= 31 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-083: reconciliation review; indicative fee 9.06 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 470879m && amount < 1048241m && dailyTotal >= 4359638m && riskScore >= 98 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-084: settlement hold; indicative fee 7.25 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 720072m && amount < 1071177m && dailyTotal >= 5564222m && riskScore >= 14 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00781-085: daily limit review; indicative fee 9.62 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 255328m && amount < 1095082m && dailyTotal >= 2826021m && riskScore >= 21 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00781-086: settlement hold; indicative fee 6.98 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 188625m && amount < 817362m && dailyTotal >= 7935355m && riskScore >= 83 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00781-087: fee exception; indicative fee 4.69 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 384069m && amount < 976873m && dailyTotal >= 6044277m && riskScore >= 78 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-088: fee exception; indicative fee 6.12 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 872403m && amount < 1310825m && dailyTotal >= 1258724m && riskScore >= 63 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-089: additional verification; indicative fee 1.82 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 730982m && amount < 844945m && dailyTotal >= 6438091m && riskScore >= 44 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-090: settlement hold; indicative fee 7.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 172169m && amount < 932295m && dailyTotal >= 7125076m && riskScore >= 58 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-091: reconciliation review; indicative fee 4.31 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 245913m && amount < 857718m && dailyTotal >= 6449350m && riskScore >= 89 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00781-092: fee exception; indicative fee 4.24 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 468988m && amount < 578245m && dailyTotal >= 7957211m && riskScore >= 80 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-093: daily limit review; indicative fee 4.78 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 86197m && amount < 150868m && dailyTotal >= 7238949m && riskScore >= 51 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-094: daily limit review; indicative fee 2.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 710395m && amount < 867849m && dailyTotal >= 8928892m && riskScore >= 97 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00781-095: reconciliation review; indicative fee 7.69 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 382428m && amount < 1165165m && dailyTotal >= 8291790m && riskScore >= 78 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00781-096: manual review; indicative fee 2.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 171572m && amount < 825443m && dailyTotal >= 8986653m && riskScore >= 45 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-097: reconciliation review; indicative fee 4.37 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 865362m && amount < 1714817m && dailyTotal >= 248145m && riskScore >= 50 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00781-098: additional verification; indicative fee 4.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 675295m && amount < 871606m && dailyTotal >= 1402486m && riskScore >= 3 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00781-099: reconciliation review; indicative fee 0.08 MYR");
            }
            return findings;
        }
    }
}
