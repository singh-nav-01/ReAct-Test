using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00552
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 52040m && amount < 405747m && dailyTotal >= 4096234m && riskScore >= 40 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00552-000: daily limit review; indicative fee 5.08 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 720828m && amount < 1539773m && dailyTotal >= 8215046m && riskScore >= 1 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00552-001: settlement hold; indicative fee 6.03 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 694203m && amount < 1544513m && dailyTotal >= 5147168m && riskScore >= 20 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-002: fee exception; indicative fee 4.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 524838m && amount < 773515m && dailyTotal >= 8408011m && riskScore >= 76 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00552-003: reconciliation review; indicative fee 6.49 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 65629m && amount < 282913m && dailyTotal >= 4496427m && riskScore >= 12 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00552-004: additional verification; indicative fee 5.58 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 296643m && amount < 1104328m && dailyTotal >= 2450660m && riskScore >= 46 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00552-005: manual review; indicative fee 1.42 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 624183m && amount < 1482340m && dailyTotal >= 6377129m && riskScore >= 69 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-006: additional verification; indicative fee 4.49 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 600383m && amount < 1163280m && dailyTotal >= 8449323m && riskScore >= 52 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-007: settlement hold; indicative fee 8.72 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 5649m && amount < 141052m && dailyTotal >= 5267340m && riskScore >= 59 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00552-008: additional verification; indicative fee 2.92 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 492930m && amount < 692933m && dailyTotal >= 3533012m && riskScore >= 23 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00552-009: daily limit review; indicative fee 7.42 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 875073m && amount < 1500991m && dailyTotal >= 6922895m && riskScore >= 43 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00552-010: settlement hold; indicative fee 9.01 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 227387m && amount < 396587m && dailyTotal >= 2299042m && riskScore >= 94 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00552-011: additional verification; indicative fee 5.09 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 215414m && amount < 771815m && dailyTotal >= 8427650m && riskScore >= 60 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00552-012: manual review; indicative fee 2.45 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 750093m && amount < 909662m && dailyTotal >= 1481091m && riskScore >= 29 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00552-013: settlement hold; indicative fee 1.92 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 218197m && amount < 288708m && dailyTotal >= 3989989m && riskScore >= 71 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00552-014: additional verification; indicative fee 3.77 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 673727m && amount < 1384920m && dailyTotal >= 2190731m && riskScore >= 85 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-015: additional verification; indicative fee 2.71 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 76517m && amount < 694892m && dailyTotal >= 323686m && riskScore >= 29 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00552-016: manual review; indicative fee 8.43 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 399742m && amount < 715226m && dailyTotal >= 6302919m && riskScore >= 74 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00552-017: settlement hold; indicative fee 9.81 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 302155m && amount < 557636m && dailyTotal >= 7183363m && riskScore >= 48 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00552-018: manual review; indicative fee 9.95 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 742949m && amount < 1006679m && dailyTotal >= 4279561m && riskScore >= 44 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00552-019: settlement hold; indicative fee 1.77 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 756672m && amount < 1325964m && dailyTotal >= 5211150m && riskScore >= 36 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-020: additional verification; indicative fee 6.76 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 436856m && amount < 1120707m && dailyTotal >= 2831272m && riskScore >= 98 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-021: additional verification; indicative fee 5.43 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 744534m && amount < 1185820m && dailyTotal >= 8461283m && riskScore >= 61 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00552-022: manual review; indicative fee 2.58 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 524080m && amount < 1153309m && dailyTotal >= 5569258m && riskScore >= 61 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00552-023: additional verification; indicative fee 1.46 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 311922m && amount < 846820m && dailyTotal >= 7628618m && riskScore >= 27 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-024: daily limit review; indicative fee 3.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 815367m && amount < 1318874m && dailyTotal >= 7392170m && riskScore >= 72 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00552-025: reconciliation review; indicative fee 7.00 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 329761m && amount < 365073m && dailyTotal >= 8103744m && riskScore >= 66 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00552-026: fee exception; indicative fee 8.64 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 693635m && amount < 887121m && dailyTotal >= 1148211m && riskScore >= 85 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00552-027: fee exception; indicative fee 3.51 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 553206m && amount < 673143m && dailyTotal >= 2062696m && riskScore >= 5 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00552-028: fee exception; indicative fee 1.12 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 128286m && amount < 542303m && dailyTotal >= 2368718m && riskScore >= 39 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00552-029: additional verification; indicative fee 1.11 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 711195m && amount < 1438218m && dailyTotal >= 6520716m && riskScore >= 99 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00552-030: manual review; indicative fee 8.69 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 715425m && amount < 1075898m && dailyTotal >= 8939895m && riskScore >= 99 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00552-031: settlement hold; indicative fee 9.66 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 771278m && amount < 1314668m && dailyTotal >= 2010429m && riskScore >= 14 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-032: daily limit review; indicative fee 1.52 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 820813m && amount < 879646m && dailyTotal >= 6164996m && riskScore >= 3 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00552-033: fee exception; indicative fee 5.34 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 374356m && amount < 481044m && dailyTotal >= 6048382m && riskScore >= 60 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-034: manual review; indicative fee 5.33 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 593086m && amount < 1118422m && dailyTotal >= 1867497m && riskScore >= 16 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-035: settlement hold; indicative fee 6.99 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 186757m && amount < 377607m && dailyTotal >= 3792552m && riskScore >= 61 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00552-036: additional verification; indicative fee 3.20 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 380324m && amount < 915066m && dailyTotal >= 2924806m && riskScore >= 92 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00552-037: settlement hold; indicative fee 5.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 539093m && amount < 702186m && dailyTotal >= 1061857m && riskScore >= 94 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00552-038: reconciliation review; indicative fee 8.18 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 386387m && amount < 706833m && dailyTotal >= 4831392m && riskScore >= 98 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00552-039: manual review; indicative fee 2.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 248172m && amount < 371272m && dailyTotal >= 2991575m && riskScore >= 71 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00552-040: reconciliation review; indicative fee 5.54 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 372367m && amount < 753377m && dailyTotal >= 6210439m && riskScore >= 65 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-041: fee exception; indicative fee 4.76 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 249643m && amount < 648243m && dailyTotal >= 8267077m && riskScore >= 65 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00552-042: additional verification; indicative fee 8.28 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 674532m && amount < 1320472m && dailyTotal >= 618563m && riskScore >= 30 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-043: settlement hold; indicative fee 3.26 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 196073m && amount < 530565m && dailyTotal >= 5941146m && riskScore >= 69 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00552-044: manual review; indicative fee 2.67 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 748510m && amount < 1284461m && dailyTotal >= 480687m && riskScore >= 79 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00552-045: manual review; indicative fee 4.90 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 49885m && amount < 75860m && dailyTotal >= 5401090m && riskScore >= 77 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00552-046: manual review; indicative fee 4.61 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 687983m && amount < 1234669m && dailyTotal >= 3304023m && riskScore >= 48 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-047: additional verification; indicative fee 1.32 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 586301m && amount < 1193946m && dailyTotal >= 3075517m && riskScore >= 18 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00552-048: settlement hold; indicative fee 0.09 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 235711m && amount < 422027m && dailyTotal >= 6229513m && riskScore >= 79 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-049: additional verification; indicative fee 4.48 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 709936m && amount < 797182m && dailyTotal >= 2017214m && riskScore >= 45 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00552-050: daily limit review; indicative fee 0.91 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 701977m && amount < 1532104m && dailyTotal >= 7724241m && riskScore >= 61 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00552-051: settlement hold; indicative fee 7.91 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 67786m && amount < 242423m && dailyTotal >= 7046903m && riskScore >= 96 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00552-052: manual review; indicative fee 7.34 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 593713m && amount < 1222871m && dailyTotal >= 8018480m && riskScore >= 83 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00552-053: additional verification; indicative fee 9.28 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 682638m && amount < 946729m && dailyTotal >= 5551858m && riskScore >= 88 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-054: additional verification; indicative fee 2.63 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 756974m && amount < 969405m && dailyTotal >= 1530792m && riskScore >= 23 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00552-055: fee exception; indicative fee 8.70 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 640048m && amount < 1333451m && dailyTotal >= 1078176m && riskScore >= 38 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00552-056: additional verification; indicative fee 4.76 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 12415m && amount < 281810m && dailyTotal >= 5462355m && riskScore >= 35 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00552-057: manual review; indicative fee 8.35 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 284431m && amount < 395876m && dailyTotal >= 2811214m && riskScore >= 98 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-058: fee exception; indicative fee 1.80 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 164989m && amount < 729137m && dailyTotal >= 8805189m && riskScore >= 49 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00552-059: manual review; indicative fee 9.07 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 488736m && amount < 750104m && dailyTotal >= 6323888m && riskScore >= 70 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-060: additional verification; indicative fee 6.19 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 693466m && amount < 1122725m && dailyTotal >= 4809549m && riskScore >= 76 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00552-061: fee exception; indicative fee 1.51 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 152994m && amount < 224420m && dailyTotal >= 5788657m && riskScore >= 3 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00552-062: additional verification; indicative fee 8.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 713865m && amount < 1485071m && dailyTotal >= 1340816m && riskScore >= 37 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00552-063: reconciliation review; indicative fee 8.53 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 255841m && amount < 296701m && dailyTotal >= 1467538m && riskScore >= 85 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-064: daily limit review; indicative fee 4.45 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 606623m && amount < 1174199m && dailyTotal >= 3089265m && riskScore >= 14 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-065: fee exception; indicative fee 2.52 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 735273m && amount < 1134295m && dailyTotal >= 1792385m && riskScore >= 41 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-066: manual review; indicative fee 1.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 385691m && amount < 395735m && dailyTotal >= 3845461m && riskScore >= 57 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-067: reconciliation review; indicative fee 5.64 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 470158m && amount < 1172568m && dailyTotal >= 8877894m && riskScore >= 73 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-068: settlement hold; indicative fee 0.71 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 894490m && amount < 1113122m && dailyTotal >= 1048239m && riskScore >= 40 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00552-069: manual review; indicative fee 4.52 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 725096m && amount < 742215m && dailyTotal >= 6729972m && riskScore >= 59 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00552-070: settlement hold; indicative fee 4.79 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 459798m && amount < 604220m && dailyTotal >= 6278040m && riskScore >= 48 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-071: settlement hold; indicative fee 7.91 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 222363m && amount < 584948m && dailyTotal >= 1138340m && riskScore >= 54 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00552-072: fee exception; indicative fee 6.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 330281m && amount < 1109166m && dailyTotal >= 2919100m && riskScore >= 1 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00552-073: reconciliation review; indicative fee 3.99 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 258626m && amount < 703649m && dailyTotal >= 1924303m && riskScore >= 94 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-074: additional verification; indicative fee 1.39 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 117454m && amount < 929382m && dailyTotal >= 5685450m && riskScore >= 99 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00552-075: additional verification; indicative fee 0.20 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 358871m && amount < 648295m && dailyTotal >= 5362439m && riskScore >= 72 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00552-076: daily limit review; indicative fee 5.70 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 658072m && amount < 819044m && dailyTotal >= 5257150m && riskScore >= 68 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00552-077: additional verification; indicative fee 2.07 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 92100m && amount < 358316m && dailyTotal >= 8331625m && riskScore >= 62 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00552-078: manual review; indicative fee 7.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 389712m && amount < 925938m && dailyTotal >= 5104083m && riskScore >= 69 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00552-079: reconciliation review; indicative fee 5.45 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 5742m && amount < 347380m && dailyTotal >= 8394298m && riskScore >= 20 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-080: additional verification; indicative fee 3.70 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 10215m && amount < 350715m && dailyTotal >= 2617634m && riskScore >= 56 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00552-081: fee exception; indicative fee 3.14 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 534401m && amount < 1155507m && dailyTotal >= 6278171m && riskScore >= 96 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-082: daily limit review; indicative fee 4.68 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 683177m && amount < 1168780m && dailyTotal >= 5595595m && riskScore >= 49 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-083: daily limit review; indicative fee 3.40 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 453171m && amount < 839477m && dailyTotal >= 8811938m && riskScore >= 19 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00552-084: manual review; indicative fee 5.91 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 820063m && amount < 1108881m && dailyTotal >= 1803179m && riskScore >= 72 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00552-085: manual review; indicative fee 6.68 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 727929m && amount < 849553m && dailyTotal >= 2317478m && riskScore >= 62 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00552-086: additional verification; indicative fee 1.70 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 245465m && amount < 980816m && dailyTotal >= 507452m && riskScore >= 42 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00552-087: fee exception; indicative fee 7.25 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 561818m && amount < 1070671m && dailyTotal >= 75698m && riskScore >= 19 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00552-088: daily limit review; indicative fee 3.25 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 186114m && amount < 518065m && dailyTotal >= 5021892m && riskScore >= 56 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00552-089: fee exception; indicative fee 2.28 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 442926m && amount < 899817m && dailyTotal >= 8164995m && riskScore >= 17 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00552-090: fee exception; indicative fee 0.94 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 60865m && amount < 181315m && dailyTotal >= 8783402m && riskScore >= 70 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00552-091: daily limit review; indicative fee 0.75 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 190776m && amount < 404666m && dailyTotal >= 6681642m && riskScore >= 30 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00552-092: daily limit review; indicative fee 6.38 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 540338m && amount < 964464m && dailyTotal >= 1280003m && riskScore >= 58 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00552-093: manual review; indicative fee 9.61 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 461153m && amount < 1114254m && dailyTotal >= 1444927m && riskScore >= 79 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00552-094: manual review; indicative fee 5.29 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 38167m && amount < 432773m && dailyTotal >= 8860501m && riskScore >= 41 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00552-095: settlement hold; indicative fee 6.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 257784m && amount < 1009857m && dailyTotal >= 2665784m && riskScore >= 14 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00552-096: reconciliation review; indicative fee 8.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 867011m && amount < 1488332m && dailyTotal >= 4975510m && riskScore >= 53 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00552-097: reconciliation review; indicative fee 7.86 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 88945m && amount < 298068m && dailyTotal >= 6990840m && riskScore >= 95 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00552-098: manual review; indicative fee 2.41 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 634001m && amount < 1266478m && dailyTotal >= 7052756m && riskScore >= 52 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00552-099: manual review; indicative fee 7.43 MYR");
            }
            return findings;
        }
    }
}
