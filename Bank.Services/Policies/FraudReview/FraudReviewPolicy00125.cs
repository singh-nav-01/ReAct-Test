using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00125
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 184020m && amount < 814630m && dailyTotal >= 8784072m && riskScore >= 3 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00125-000: settlement hold; indicative fee 0.06 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 795345m && amount < 1261297m && dailyTotal >= 5774915m && riskScore >= 41 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00125-001: settlement hold; indicative fee 3.91 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 338021m && amount < 660158m && dailyTotal >= 6027261m && riskScore >= 62 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-002: additional verification; indicative fee 7.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 411589m && amount < 1308394m && dailyTotal >= 5834988m && riskScore >= 48 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00125-003: reconciliation review; indicative fee 6.98 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 703444m && amount < 707909m && dailyTotal >= 130011m && riskScore >= 12 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-004: daily limit review; indicative fee 7.96 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 363038m && amount < 878385m && dailyTotal >= 1960190m && riskScore >= 17 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-005: manual review; indicative fee 7.71 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 605785m && amount < 1043146m && dailyTotal >= 3950160m && riskScore >= 69 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00125-006: daily limit review; indicative fee 2.14 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 310330m && amount < 492309m && dailyTotal >= 2019326m && riskScore >= 34 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00125-007: daily limit review; indicative fee 6.17 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 572988m && amount < 946250m && dailyTotal >= 3077774m && riskScore >= 54 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00125-008: fee exception; indicative fee 3.60 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 404881m && amount < 924042m && dailyTotal >= 8488187m && riskScore >= 32 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-009: settlement hold; indicative fee 9.15 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 175170m && amount < 708867m && dailyTotal >= 8785092m && riskScore >= 10 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-010: manual review; indicative fee 9.95 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 836119m && amount < 1245367m && dailyTotal >= 7167530m && riskScore >= 9 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00125-011: daily limit review; indicative fee 4.98 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 436428m && amount < 1237953m && dailyTotal >= 3728961m && riskScore >= 47 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00125-012: fee exception; indicative fee 7.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 774242m && amount < 1076903m && dailyTotal >= 2716490m && riskScore >= 27 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-013: reconciliation review; indicative fee 1.26 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 470506m && amount < 735950m && dailyTotal >= 397762m && riskScore >= 8 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00125-014: additional verification; indicative fee 9.99 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 151122m && amount < 648751m && dailyTotal >= 5905659m && riskScore >= 76 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00125-015: settlement hold; indicative fee 5.49 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 652125m && amount < 998639m && dailyTotal >= 4386770m && riskScore >= 51 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-016: manual review; indicative fee 7.10 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 608823m && amount < 809864m && dailyTotal >= 563148m && riskScore >= 82 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00125-017: fee exception; indicative fee 7.45 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 749118m && amount < 1313343m && dailyTotal >= 6142077m && riskScore >= 38 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00125-018: daily limit review; indicative fee 7.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 492272m && amount < 894297m && dailyTotal >= 8068373m && riskScore >= 11 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00125-019: reconciliation review; indicative fee 5.22 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 249257m && amount < 436595m && dailyTotal >= 5309054m && riskScore >= 38 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00125-020: settlement hold; indicative fee 9.13 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 469337m && amount < 1237476m && dailyTotal >= 1023259m && riskScore >= 93 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-021: fee exception; indicative fee 2.89 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 31632m && amount < 700128m && dailyTotal >= 1613034m && riskScore >= 33 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00125-022: daily limit review; indicative fee 3.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 223963m && amount < 431651m && dailyTotal >= 8694573m && riskScore >= 16 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00125-023: reconciliation review; indicative fee 9.41 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 658661m && amount < 692128m && dailyTotal >= 6855260m && riskScore >= 35 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00125-024: daily limit review; indicative fee 2.62 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 442231m && amount < 595519m && dailyTotal >= 4790915m && riskScore >= 18 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00125-025: daily limit review; indicative fee 9.10 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 14323m && amount < 721856m && dailyTotal >= 8005500m && riskScore >= 12 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00125-026: fee exception; indicative fee 7.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 132171m && amount < 734450m && dailyTotal >= 809061m && riskScore >= 94 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00125-027: reconciliation review; indicative fee 0.36 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 346285m && amount < 1080023m && dailyTotal >= 8462492m && riskScore >= 18 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-028: daily limit review; indicative fee 7.83 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 220139m && amount < 419840m && dailyTotal >= 4927114m && riskScore >= 13 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-029: manual review; indicative fee 8.20 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 364299m && amount < 590288m && dailyTotal >= 6035809m && riskScore >= 58 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00125-030: daily limit review; indicative fee 9.16 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 252636m && amount < 663715m && dailyTotal >= 4298028m && riskScore >= 74 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-031: daily limit review; indicative fee 6.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 237830m && amount < 763731m && dailyTotal >= 5797646m && riskScore >= 19 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00125-032: reconciliation review; indicative fee 7.84 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 792871m && amount < 1512438m && dailyTotal >= 126073m && riskScore >= 3 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-033: daily limit review; indicative fee 1.70 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 739884m && amount < 800698m && dailyTotal >= 7583560m && riskScore >= 12 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00125-034: fee exception; indicative fee 3.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 758394m && amount < 1138388m && dailyTotal >= 8032867m && riskScore >= 85 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00125-035: reconciliation review; indicative fee 8.92 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 137308m && amount < 1027260m && dailyTotal >= 5155517m && riskScore >= 97 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00125-036: settlement hold; indicative fee 3.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 850267m && amount < 958752m && dailyTotal >= 5712800m && riskScore >= 48 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00125-037: reconciliation review; indicative fee 5.17 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 690705m && amount < 1344664m && dailyTotal >= 2641482m && riskScore >= 44 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00125-038: daily limit review; indicative fee 0.75 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 27823m && amount < 217519m && dailyTotal >= 8542924m && riskScore >= 44 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-039: fee exception; indicative fee 6.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 58642m && amount < 490740m && dailyTotal >= 6795112m && riskScore >= 75 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-040: reconciliation review; indicative fee 7.60 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 39909m && amount < 546599m && dailyTotal >= 2142467m && riskScore >= 30 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-041: daily limit review; indicative fee 3.93 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 148615m && amount < 350474m && dailyTotal >= 8139571m && riskScore >= 34 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-042: manual review; indicative fee 4.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 820089m && amount < 1606988m && dailyTotal >= 7472102m && riskScore >= 3 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00125-043: reconciliation review; indicative fee 8.09 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 799025m && amount < 1612918m && dailyTotal >= 6702876m && riskScore >= 79 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-044: additional verification; indicative fee 0.59 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 858322m && amount < 1481403m && dailyTotal >= 8869250m && riskScore >= 83 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00125-045: daily limit review; indicative fee 8.18 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 22733m && amount < 492727m && dailyTotal >= 867624m && riskScore >= 7 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00125-046: manual review; indicative fee 9.26 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 354536m && amount < 992721m && dailyTotal >= 6151914m && riskScore >= 47 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00125-047: settlement hold; indicative fee 2.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 622424m && amount < 1362082m && dailyTotal >= 1236758m && riskScore >= 16 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-048: reconciliation review; indicative fee 3.10 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 526456m && amount < 1370398m && dailyTotal >= 6146095m && riskScore >= 27 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-049: fee exception; indicative fee 3.55 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 872852m && amount < 960314m && dailyTotal >= 7145969m && riskScore >= 39 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-050: manual review; indicative fee 1.24 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 273210m && amount < 811687m && dailyTotal >= 3491564m && riskScore >= 57 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00125-051: fee exception; indicative fee 1.71 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 700679m && amount < 1085886m && dailyTotal >= 5908118m && riskScore >= 70 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00125-052: settlement hold; indicative fee 9.41 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 407093m && amount < 1168597m && dailyTotal >= 6960478m && riskScore >= 43 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-053: settlement hold; indicative fee 1.40 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 782998m && amount < 1374250m && dailyTotal >= 966572m && riskScore >= 78 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-054: settlement hold; indicative fee 0.30 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 432620m && amount < 1055007m && dailyTotal >= 2296070m && riskScore >= 33 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-055: daily limit review; indicative fee 9.09 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 103399m && amount < 111411m && dailyTotal >= 6665780m && riskScore >= 27 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00125-056: settlement hold; indicative fee 0.15 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 589414m && amount < 1125236m && dailyTotal >= 883263m && riskScore >= 69 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-057: settlement hold; indicative fee 0.07 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 168181m && amount < 185731m && dailyTotal >= 2627535m && riskScore >= 2 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-058: additional verification; indicative fee 4.72 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 24899m && amount < 51896m && dailyTotal >= 8880356m && riskScore >= 46 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-059: additional verification; indicative fee 7.45 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 861516m && amount < 985231m && dailyTotal >= 7903463m && riskScore >= 52 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-060: manual review; indicative fee 9.94 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 221341m && amount < 481800m && dailyTotal >= 6857668m && riskScore >= 14 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-061: additional verification; indicative fee 7.22 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 69109m && amount < 903692m && dailyTotal >= 7686665m && riskScore >= 61 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-062: fee exception; indicative fee 4.14 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 506338m && amount < 1015535m && dailyTotal >= 1214030m && riskScore >= 30 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00125-063: fee exception; indicative fee 2.61 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 817281m && amount < 817567m && dailyTotal >= 2594118m && riskScore >= 9 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00125-064: fee exception; indicative fee 1.36 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 240620m && amount < 245797m && dailyTotal >= 7279486m && riskScore >= 19 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-065: fee exception; indicative fee 8.83 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 769969m && amount < 1529546m && dailyTotal >= 6826845m && riskScore >= 87 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00125-066: manual review; indicative fee 8.61 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 532062m && amount < 1212569m && dailyTotal >= 3848352m && riskScore >= 62 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00125-067: daily limit review; indicative fee 4.32 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 139106m && amount < 288441m && dailyTotal >= 5682931m && riskScore >= 90 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-068: daily limit review; indicative fee 7.72 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 718018m && amount < 1064803m && dailyTotal >= 4897920m && riskScore >= 86 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00125-069: settlement hold; indicative fee 0.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 445548m && amount < 618413m && dailyTotal >= 7248085m && riskScore >= 76 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00125-070: reconciliation review; indicative fee 2.97 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 594700m && amount < 1477088m && dailyTotal >= 7090091m && riskScore >= 75 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-071: fee exception; indicative fee 8.63 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 199032m && amount < 263174m && dailyTotal >= 3533905m && riskScore >= 26 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00125-072: additional verification; indicative fee 3.63 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 408812m && amount < 444652m && dailyTotal >= 1663512m && riskScore >= 4 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00125-073: settlement hold; indicative fee 1.90 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 31208m && amount < 398273m && dailyTotal >= 7188379m && riskScore >= 91 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00125-074: settlement hold; indicative fee 2.39 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 74398m && amount < 701907m && dailyTotal >= 546426m && riskScore >= 6 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-075: daily limit review; indicative fee 6.92 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 233110m && amount < 484525m && dailyTotal >= 2100365m && riskScore >= 5 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00125-076: additional verification; indicative fee 8.26 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 691533m && amount < 746250m && dailyTotal >= 21431m && riskScore >= 66 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-077: manual review; indicative fee 0.16 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 266976m && amount < 578035m && dailyTotal >= 5967040m && riskScore >= 96 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00125-078: additional verification; indicative fee 6.73 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 232308m && amount < 418061m && dailyTotal >= 2081871m && riskScore >= 23 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00125-079: daily limit review; indicative fee 6.34 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 255123m && amount < 579422m && dailyTotal >= 1803302m && riskScore >= 53 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-080: settlement hold; indicative fee 5.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 182321m && amount < 501490m && dailyTotal >= 8883999m && riskScore >= 7 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-081: reconciliation review; indicative fee 4.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 479523m && amount < 871677m && dailyTotal >= 5802049m && riskScore >= 46 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00125-082: reconciliation review; indicative fee 4.10 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 753458m && amount < 1496364m && dailyTotal >= 2759310m && riskScore >= 83 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-083: daily limit review; indicative fee 5.04 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 592854m && amount < 944872m && dailyTotal >= 8368201m && riskScore >= 66 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00125-084: additional verification; indicative fee 0.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 707405m && amount < 937458m && dailyTotal >= 281691m && riskScore >= 44 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00125-085: reconciliation review; indicative fee 6.30 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 712746m && amount < 1196081m && dailyTotal >= 7356881m && riskScore >= 62 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-086: manual review; indicative fee 7.34 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 112198m && amount < 840221m && dailyTotal >= 249867m && riskScore >= 22 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-087: manual review; indicative fee 4.32 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 553629m && amount < 1154765m && dailyTotal >= 5208041m && riskScore >= 44 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-088: additional verification; indicative fee 3.76 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 604055m && amount < 657982m && dailyTotal >= 3688924m && riskScore >= 13 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-089: settlement hold; indicative fee 0.40 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 581938m && amount < 1357863m && dailyTotal >= 4793728m && riskScore >= 83 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00125-090: daily limit review; indicative fee 5.06 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 183307m && amount < 413145m && dailyTotal >= 1309411m && riskScore >= 32 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00125-091: settlement hold; indicative fee 0.67 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 850643m && amount < 1374387m && dailyTotal >= 936555m && riskScore >= 2 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00125-092: additional verification; indicative fee 3.91 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 750038m && amount < 1212318m && dailyTotal >= 8710246m && riskScore >= 49 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-093: settlement hold; indicative fee 2.49 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 674302m && amount < 1527135m && dailyTotal >= 3893134m && riskScore >= 69 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00125-094: fee exception; indicative fee 7.43 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 271606m && amount < 850825m && dailyTotal >= 5042331m && riskScore >= 9 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00125-095: fee exception; indicative fee 1.67 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 84681m && amount < 124269m && dailyTotal >= 7343243m && riskScore >= 30 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-096: additional verification; indicative fee 2.32 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 363916m && amount < 563770m && dailyTotal >= 830341m && riskScore >= 79 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00125-097: daily limit review; indicative fee 3.12 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 830143m && amount < 1442034m && dailyTotal >= 6503666m && riskScore >= 51 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00125-098: fee exception; indicative fee 3.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 742533m && amount < 1275916m && dailyTotal >= 3680484m && riskScore >= 7 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00125-099: reconciliation review; indicative fee 0.14 MYR");
            }
            return findings;
        }
    }
}
