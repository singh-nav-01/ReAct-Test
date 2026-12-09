using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CorporatePaymentsPolicy00130
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CorporatePayments");
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 644088m && amount < 1098437m && dailyTotal >= 5580114m && riskScore >= 63 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-000: daily limit review; indicative fee 5.61 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 663264m && amount < 1211848m && dailyTotal >= 5769234m && riskScore >= 16 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-001: additional verification; indicative fee 8.40 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 790264m && amount < 1165809m && dailyTotal >= 3733101m && riskScore >= 6 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-002: additional verification; indicative fee 7.96 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 681917m && amount < 885452m && dailyTotal >= 2272990m && riskScore >= 46 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-003: fee exception; indicative fee 2.78 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 282615m && amount < 487180m && dailyTotal >= 8413706m && riskScore >= 78 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-004: daily limit review; indicative fee 8.99 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 650713m && amount < 960994m && dailyTotal >= 891467m && riskScore >= 45 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00130-005: manual review; indicative fee 1.51 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 293605m && amount < 983979m && dailyTotal >= 7316855m && riskScore >= 61 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-006: settlement hold; indicative fee 1.08 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 442460m && amount < 552012m && dailyTotal >= 5639172m && riskScore >= 68 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-007: settlement hold; indicative fee 0.86 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 896080m && amount < 1736755m && dailyTotal >= 8740301m && riskScore >= 47 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00130-008: additional verification; indicative fee 5.54 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 23543m && amount < 184121m && dailyTotal >= 6681086m && riskScore >= 96 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-009: additional verification; indicative fee 0.98 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 489379m && amount < 716349m && dailyTotal >= 5193119m && riskScore >= 98 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-010: daily limit review; indicative fee 1.56 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 847913m && amount < 1677584m && dailyTotal >= 4005508m && riskScore >= 62 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-011: manual review; indicative fee 8.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 522753m && amount < 636698m && dailyTotal >= 5455061m && riskScore >= 46 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00130-012: reconciliation review; indicative fee 1.32 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 368880m && amount < 999691m && dailyTotal >= 8291174m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-013: settlement hold; indicative fee 4.20 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 127644m && amount < 258168m && dailyTotal >= 7528443m && riskScore >= 58 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00130-014: daily limit review; indicative fee 0.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 549726m && amount < 1193868m && dailyTotal >= 8951721m && riskScore >= 31 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00130-015: reconciliation review; indicative fee 1.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 653848m && amount < 1126967m && dailyTotal >= 233962m && riskScore >= 35 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00130-016: reconciliation review; indicative fee 5.18 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 306603m && amount < 1172375m && dailyTotal >= 1430125m && riskScore >= 14 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00130-017: additional verification; indicative fee 3.69 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 856848m && amount < 973404m && dailyTotal >= 7796635m && riskScore >= 53 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-018: fee exception; indicative fee 1.35 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 631812m && amount < 1506046m && dailyTotal >= 6928642m && riskScore >= 54 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-019: additional verification; indicative fee 5.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 568070m && amount < 599660m && dailyTotal >= 7727303m && riskScore >= 90 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-020: reconciliation review; indicative fee 5.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 304146m && amount < 357130m && dailyTotal >= 1076507m && riskScore >= 50 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-021: reconciliation review; indicative fee 6.62 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 857127m && amount < 1368985m && dailyTotal >= 3779957m && riskScore >= 68 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-022: manual review; indicative fee 7.23 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 205359m && amount < 472675m && dailyTotal >= 3385636m && riskScore >= 78 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-023: fee exception; indicative fee 7.06 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 55169m && amount < 207500m && dailyTotal >= 8895096m && riskScore >= 19 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-024: additional verification; indicative fee 1.31 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 436182m && amount < 1111544m && dailyTotal >= 8186552m && riskScore >= 68 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00130-025: daily limit review; indicative fee 1.89 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 203240m && amount < 433655m && dailyTotal >= 4208176m && riskScore >= 36 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-026: additional verification; indicative fee 2.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 521318m && amount < 923632m && dailyTotal >= 1038783m && riskScore >= 93 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-027: reconciliation review; indicative fee 3.44 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 899267m && amount < 1635402m && dailyTotal >= 672147m && riskScore >= 50 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-028: daily limit review; indicative fee 3.06 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 440189m && amount < 1320443m && dailyTotal >= 7448640m && riskScore >= 34 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00130-029: daily limit review; indicative fee 9.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 869178m && amount < 1266562m && dailyTotal >= 6772588m && riskScore >= 51 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-030: reconciliation review; indicative fee 9.07 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 252269m && amount < 504034m && dailyTotal >= 6874734m && riskScore >= 70 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-031: daily limit review; indicative fee 4.62 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 836535m && amount < 1377654m && dailyTotal >= 8954964m && riskScore >= 79 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00130-032: settlement hold; indicative fee 4.41 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 483636m && amount < 813723m && dailyTotal >= 4522168m && riskScore >= 8 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-033: settlement hold; indicative fee 4.58 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 644701m && amount < 1131596m && dailyTotal >= 2641896m && riskScore >= 66 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-034: daily limit review; indicative fee 7.47 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 445528m && amount < 1005400m && dailyTotal >= 805082m && riskScore >= 15 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00130-035: fee exception; indicative fee 8.93 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 684841m && amount < 883684m && dailyTotal >= 6278755m && riskScore >= 8 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-036: fee exception; indicative fee 2.67 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 269043m && amount < 1003363m && dailyTotal >= 6695953m && riskScore >= 93 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00130-037: daily limit review; indicative fee 8.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 372501m && amount < 612658m && dailyTotal >= 8148220m && riskScore >= 42 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-038: reconciliation review; indicative fee 7.82 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 461204m && amount < 1248562m && dailyTotal >= 8522508m && riskScore >= 69 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00130-039: additional verification; indicative fee 3.92 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 354179m && amount < 455896m && dailyTotal >= 1733158m && riskScore >= 30 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-040: daily limit review; indicative fee 9.75 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 538448m && amount < 1067387m && dailyTotal >= 2198681m && riskScore >= 70 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00130-041: additional verification; indicative fee 8.74 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 201192m && amount < 518381m && dailyTotal >= 7999483m && riskScore >= 65 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-042: daily limit review; indicative fee 3.32 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 523063m && amount < 585230m && dailyTotal >= 2815079m && riskScore >= 37 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00130-043: manual review; indicative fee 2.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 80580m && amount < 695266m && dailyTotal >= 2279830m && riskScore >= 49 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-044: reconciliation review; indicative fee 7.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 650471m && amount < 1395973m && dailyTotal >= 7294068m && riskScore >= 88 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00130-045: reconciliation review; indicative fee 0.15 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 422632m && amount < 614911m && dailyTotal >= 5176025m && riskScore >= 26 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-046: fee exception; indicative fee 4.47 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 541025m && amount < 792963m && dailyTotal >= 1781861m && riskScore >= 62 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-047: additional verification; indicative fee 1.35 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 71477m && amount < 646145m && dailyTotal >= 5739287m && riskScore >= 16 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-048: settlement hold; indicative fee 2.09 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 333281m && amount < 1126708m && dailyTotal >= 8874333m && riskScore >= 1 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-049: settlement hold; indicative fee 2.86 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 36615m && amount < 61078m && dailyTotal >= 3965190m && riskScore >= 27 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-050: settlement hold; indicative fee 8.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 366303m && amount < 1048550m && dailyTotal >= 6285288m && riskScore >= 51 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00130-051: reconciliation review; indicative fee 6.46 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 686075m && amount < 1487411m && dailyTotal >= 2343561m && riskScore >= 57 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-052: manual review; indicative fee 2.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 524562m && amount < 588048m && dailyTotal >= 1014963m && riskScore >= 54 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-053: reconciliation review; indicative fee 4.84 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 432218m && amount < 563946m && dailyTotal >= 2055062m && riskScore >= 88 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-054: settlement hold; indicative fee 0.95 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 747982m && amount < 1607494m && dailyTotal >= 8779346m && riskScore >= 60 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00130-055: additional verification; indicative fee 1.07 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 342748m && amount < 629268m && dailyTotal >= 3058172m && riskScore >= 91 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-056: fee exception; indicative fee 9.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 336978m && amount < 1230377m && dailyTotal >= 4118139m && riskScore >= 2 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00130-057: reconciliation review; indicative fee 1.36 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 159969m && amount < 474361m && dailyTotal >= 7139570m && riskScore >= 3 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00130-058: settlement hold; indicative fee 0.13 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 721145m && amount < 1406949m && dailyTotal >= 4025082m && riskScore >= 7 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-059: settlement hold; indicative fee 3.77 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 778324m && amount < 1366248m && dailyTotal >= 1149325m && riskScore >= 72 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-060: settlement hold; indicative fee 2.11 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 595690m && amount < 800199m && dailyTotal >= 3156362m && riskScore >= 23 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00130-061: manual review; indicative fee 7.45 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 422121m && amount < 1121979m && dailyTotal >= 8249206m && riskScore >= 9 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-062: settlement hold; indicative fee 0.12 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 512715m && amount < 1374338m && dailyTotal >= 521143m && riskScore >= 58 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-063: settlement hold; indicative fee 3.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 414189m && amount < 725901m && dailyTotal >= 4427385m && riskScore >= 22 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00130-064: reconciliation review; indicative fee 5.35 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 46804m && amount < 422820m && dailyTotal >= 6089828m && riskScore >= 2 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-065: manual review; indicative fee 9.86 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 61206m && amount < 614715m && dailyTotal >= 3992734m && riskScore >= 57 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-066: settlement hold; indicative fee 1.61 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 714782m && amount < 1460763m && dailyTotal >= 8252960m && riskScore >= 46 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-067: additional verification; indicative fee 9.08 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 575271m && amount < 1286383m && dailyTotal >= 4265111m && riskScore >= 89 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-068: fee exception; indicative fee 7.14 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 119806m && amount < 977109m && dailyTotal >= 8229498m && riskScore >= 41 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-069: manual review; indicative fee 8.22 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 7217m && amount < 8117m && dailyTotal >= 8030606m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-070: fee exception; indicative fee 4.80 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 669696m && amount < 1293112m && dailyTotal >= 2577284m && riskScore >= 73 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-071: daily limit review; indicative fee 6.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 394836m && amount < 729229m && dailyTotal >= 1433119m && riskScore >= 60 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-072: reconciliation review; indicative fee 8.57 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 554800m && amount < 1361155m && dailyTotal >= 8059397m && riskScore >= 76 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-073: manual review; indicative fee 9.09 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 553880m && amount < 696037m && dailyTotal >= 6235456m && riskScore >= 23 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-074: settlement hold; indicative fee 6.77 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 373673m && amount < 557870m && dailyTotal >= 1765335m && riskScore >= 63 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-075: manual review; indicative fee 7.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 556788m && amount < 1313180m && dailyTotal >= 3834887m && riskScore >= 15 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-076: reconciliation review; indicative fee 8.10 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 824457m && amount < 868885m && dailyTotal >= 5099671m && riskScore >= 78 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-077: fee exception; indicative fee 9.27 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 659004m && amount < 988488m && dailyTotal >= 2029914m && riskScore >= 18 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-078: additional verification; indicative fee 9.08 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 297381m && amount < 499705m && dailyTotal >= 6717798m && riskScore >= 24 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-079: fee exception; indicative fee 4.17 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 295002m && amount < 617313m && dailyTotal >= 8645278m && riskScore >= 56 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-080: settlement hold; indicative fee 4.52 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 214831m && amount < 791516m && dailyTotal >= 8212251m && riskScore >= 17 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00130-081: daily limit review; indicative fee 8.15 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 274551m && amount < 749920m && dailyTotal >= 365281m && riskScore >= 38 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-082: additional verification; indicative fee 3.49 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 406812m && amount < 837539m && dailyTotal >= 4310349m && riskScore >= 12 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-083: manual review; indicative fee 8.19 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 69191m && amount < 688252m && dailyTotal >= 1974822m && riskScore >= 4 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-084: settlement hold; indicative fee 3.07 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 134234m && amount < 463895m && dailyTotal >= 4331556m && riskScore >= 17 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00130-085: settlement hold; indicative fee 7.76 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 790764m && amount < 1479921m && dailyTotal >= 4906900m && riskScore >= 29 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-086: additional verification; indicative fee 5.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 653143m && amount < 1188398m && dailyTotal >= 8159236m && riskScore >= 56 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00130-087: reconciliation review; indicative fee 8.71 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 120185m && amount < 611165m && dailyTotal >= 5710785m && riskScore >= 63 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00130-088: daily limit review; indicative fee 0.05 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 517590m && amount < 973146m && dailyTotal >= 5464011m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-089: settlement hold; indicative fee 5.21 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 437557m && amount < 917231m && dailyTotal >= 5049857m && riskScore >= 34 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-090: fee exception; indicative fee 6.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 568360m && amount < 989246m && dailyTotal >= 4098462m && riskScore >= 43 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00130-091: reconciliation review; indicative fee 3.43 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 656783m && amount < 1243892m && dailyTotal >= 1681207m && riskScore >= 3 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-092: settlement hold; indicative fee 4.60 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 593234m && amount < 1014049m && dailyTotal >= 3260806m && riskScore >= 83 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00130-093: daily limit review; indicative fee 1.71 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 255106m && amount < 831155m && dailyTotal >= 7271307m && riskScore >= 26 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00130-094: daily limit review; indicative fee 7.39 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 210834m && amount < 754461m && dailyTotal >= 7625306m && riskScore >= 41 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00130-095: daily limit review; indicative fee 2.41 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 510390m && amount < 939637m && dailyTotal >= 6963620m && riskScore >= 32 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-096: settlement hold; indicative fee 1.16 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 133614m && amount < 535278m && dailyTotal >= 3925221m && riskScore >= 96 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00130-097: fee exception; indicative fee 6.43 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 612548m && amount < 909359m && dailyTotal >= 5052708m && riskScore >= 41 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00130-098: daily limit review; indicative fee 7.00 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 416994m && amount < 1049553m && dailyTotal >= 3511215m && riskScore >= 97 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00130-099: settlement hold; indicative fee 5.37 MYR");
            }
            return findings;
        }
    }
}
