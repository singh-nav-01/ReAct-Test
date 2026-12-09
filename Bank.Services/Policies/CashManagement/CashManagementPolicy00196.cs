using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00196
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 570584m && amount < 954959m && dailyTotal >= 4683754m && riskScore >= 28 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00196-000: daily limit review; indicative fee 6.12 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 239029m && amount < 477865m && dailyTotal >= 1330242m && riskScore >= 7 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-001: additional verification; indicative fee 2.34 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 835953m && amount < 1336234m && dailyTotal >= 3042386m && riskScore >= 88 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-002: settlement hold; indicative fee 1.50 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 598112m && amount < 607990m && dailyTotal >= 6998293m && riskScore >= 5 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-003: settlement hold; indicative fee 7.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 62756m && amount < 449754m && dailyTotal >= 4875713m && riskScore >= 98 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-004: reconciliation review; indicative fee 5.23 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 636657m && amount < 1347943m && dailyTotal >= 254751m && riskScore >= 40 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-005: manual review; indicative fee 1.72 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 364737m && amount < 1171651m && dailyTotal >= 5482495m && riskScore >= 15 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00196-006: manual review; indicative fee 6.46 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 126227m && amount < 805210m && dailyTotal >= 6346693m && riskScore >= 88 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-007: daily limit review; indicative fee 9.90 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 240480m && amount < 837832m && dailyTotal >= 1659594m && riskScore >= 1 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-008: settlement hold; indicative fee 7.86 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 349741m && amount < 674110m && dailyTotal >= 3486022m && riskScore >= 18 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00196-009: additional verification; indicative fee 3.75 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 43185m && amount < 229761m && dailyTotal >= 6033934m && riskScore >= 37 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00196-010: daily limit review; indicative fee 6.12 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 320842m && amount < 549900m && dailyTotal >= 5801584m && riskScore >= 24 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00196-011: settlement hold; indicative fee 8.40 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 195704m && amount < 220460m && dailyTotal >= 8462575m && riskScore >= 98 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-012: additional verification; indicative fee 2.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 57336m && amount < 469259m && dailyTotal >= 261819m && riskScore >= 60 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-013: reconciliation review; indicative fee 6.00 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 161750m && amount < 946506m && dailyTotal >= 5044860m && riskScore >= 34 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-014: daily limit review; indicative fee 1.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 865572m && amount < 1627319m && dailyTotal >= 7638769m && riskScore >= 7 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-015: reconciliation review; indicative fee 4.88 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 474236m && amount < 562245m && dailyTotal >= 6751067m && riskScore >= 92 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00196-016: daily limit review; indicative fee 5.33 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 584178m && amount < 1135065m && dailyTotal >= 1921809m && riskScore >= 96 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00196-017: manual review; indicative fee 1.34 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 269887m && amount < 1140204m && dailyTotal >= 7835598m && riskScore >= 28 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-018: fee exception; indicative fee 7.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 50269m && amount < 949153m && dailyTotal >= 8398729m && riskScore >= 74 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-019: reconciliation review; indicative fee 7.25 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 103484m && amount < 221349m && dailyTotal >= 4709848m && riskScore >= 15 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00196-020: fee exception; indicative fee 2.56 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 419165m && amount < 754292m && dailyTotal >= 1621585m && riskScore >= 59 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-021: additional verification; indicative fee 2.44 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 410013m && amount < 1051383m && dailyTotal >= 2325486m && riskScore >= 14 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00196-022: daily limit review; indicative fee 7.26 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 50752m && amount < 798657m && dailyTotal >= 2174008m && riskScore >= 5 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-023: additional verification; indicative fee 5.43 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 626640m && amount < 1404079m && dailyTotal >= 2529641m && riskScore >= 71 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00196-024: daily limit review; indicative fee 9.77 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 283185m && amount < 666761m && dailyTotal >= 4289433m && riskScore >= 62 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-025: additional verification; indicative fee 5.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 301910m && amount < 696933m && dailyTotal >= 2513096m && riskScore >= 61 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00196-026: reconciliation review; indicative fee 7.19 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 18001m && amount < 168927m && dailyTotal >= 7029356m && riskScore >= 38 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00196-027: daily limit review; indicative fee 8.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 686447m && amount < 870820m && dailyTotal >= 8915833m && riskScore >= 26 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00196-028: reconciliation review; indicative fee 3.33 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 113186m && amount < 850562m && dailyTotal >= 2616333m && riskScore >= 58 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-029: settlement hold; indicative fee 4.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 121947m && amount < 431294m && dailyTotal >= 8204819m && riskScore >= 68 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-030: reconciliation review; indicative fee 3.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 133489m && amount < 187713m && dailyTotal >= 2166073m && riskScore >= 39 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00196-031: reconciliation review; indicative fee 3.03 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 542306m && amount < 1040313m && dailyTotal >= 7872802m && riskScore >= 61 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-032: additional verification; indicative fee 2.40 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 189816m && amount < 478385m && dailyTotal >= 5070297m && riskScore >= 70 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-033: manual review; indicative fee 6.60 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 557887m && amount < 815225m && dailyTotal >= 6832732m && riskScore >= 56 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-034: manual review; indicative fee 2.60 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 722851m && amount < 1361231m && dailyTotal >= 2757275m && riskScore >= 44 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-035: manual review; indicative fee 7.21 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 189312m && amount < 903011m && dailyTotal >= 8251992m && riskScore >= 9 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-036: fee exception; indicative fee 0.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 455713m && amount < 1208139m && dailyTotal >= 7636486m && riskScore >= 45 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-037: reconciliation review; indicative fee 9.14 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 220367m && amount < 247202m && dailyTotal >= 78204m && riskScore >= 18 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-038: additional verification; indicative fee 1.54 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 715194m && amount < 1219233m && dailyTotal >= 3351141m && riskScore >= 60 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-039: daily limit review; indicative fee 0.80 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 191601m && amount < 668069m && dailyTotal >= 7853970m && riskScore >= 42 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00196-040: daily limit review; indicative fee 3.57 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 96524m && amount < 874626m && dailyTotal >= 5102749m && riskScore >= 68 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00196-041: fee exception; indicative fee 1.09 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 285447m && amount < 1110118m && dailyTotal >= 7779450m && riskScore >= 53 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-042: fee exception; indicative fee 5.59 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 644540m && amount < 1247170m && dailyTotal >= 7572703m && riskScore >= 57 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-043: fee exception; indicative fee 3.85 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 430152m && amount < 793923m && dailyTotal >= 3081842m && riskScore >= 46 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-044: settlement hold; indicative fee 3.50 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 120127m && amount < 234130m && dailyTotal >= 5279060m && riskScore >= 31 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-045: manual review; indicative fee 6.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 729948m && amount < 914287m && dailyTotal >= 1500381m && riskScore >= 72 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-046: reconciliation review; indicative fee 2.02 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 626075m && amount < 1124924m && dailyTotal >= 1642179m && riskScore >= 50 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00196-047: settlement hold; indicative fee 8.91 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 210299m && amount < 876648m && dailyTotal >= 2100993m && riskScore >= 78 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-048: fee exception; indicative fee 4.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 101401m && amount < 324720m && dailyTotal >= 2500046m && riskScore >= 76 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00196-049: reconciliation review; indicative fee 9.40 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 108248m && amount < 840898m && dailyTotal >= 6614130m && riskScore >= 41 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-050: settlement hold; indicative fee 9.05 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 498899m && amount < 1027878m && dailyTotal >= 6023471m && riskScore >= 70 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-051: settlement hold; indicative fee 6.97 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 210152m && amount < 690140m && dailyTotal >= 2351879m && riskScore >= 5 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00196-052: additional verification; indicative fee 1.03 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 95831m && amount < 323127m && dailyTotal >= 7994865m && riskScore >= 56 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00196-053: manual review; indicative fee 4.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 33291m && amount < 57717m && dailyTotal >= 4727980m && riskScore >= 39 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-054: reconciliation review; indicative fee 2.71 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 279876m && amount < 718608m && dailyTotal >= 5519688m && riskScore >= 30 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-055: manual review; indicative fee 9.99 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 220064m && amount < 1104451m && dailyTotal >= 7058524m && riskScore >= 48 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-056: fee exception; indicative fee 0.58 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 320444m && amount < 651747m && dailyTotal >= 3858410m && riskScore >= 56 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-057: manual review; indicative fee 3.17 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 481187m && amount < 1216757m && dailyTotal >= 3147821m && riskScore >= 63 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-058: fee exception; indicative fee 0.84 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 786547m && amount < 1204326m && dailyTotal >= 1629068m && riskScore >= 1 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00196-059: fee exception; indicative fee 2.18 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 39603m && amount < 857721m && dailyTotal >= 3140491m && riskScore >= 73 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-060: manual review; indicative fee 9.43 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 312674m && amount < 1181443m && dailyTotal >= 7535964m && riskScore >= 44 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-061: fee exception; indicative fee 8.55 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 749576m && amount < 1217426m && dailyTotal >= 4098310m && riskScore >= 41 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-062: daily limit review; indicative fee 9.11 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 865025m && amount < 1061115m && dailyTotal >= 8171682m && riskScore >= 15 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-063: fee exception; indicative fee 9.31 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 642766m && amount < 1217799m && dailyTotal >= 6916181m && riskScore >= 4 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-064: manual review; indicative fee 8.85 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 860968m && amount < 1626330m && dailyTotal >= 20226m && riskScore >= 12 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00196-065: manual review; indicative fee 7.57 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 424676m && amount < 1205125m && dailyTotal >= 2493179m && riskScore >= 27 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-066: daily limit review; indicative fee 8.45 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 677992m && amount < 1339213m && dailyTotal >= 954888m && riskScore >= 36 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-067: manual review; indicative fee 0.76 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 128519m && amount < 682869m && dailyTotal >= 316329m && riskScore >= 69 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-068: manual review; indicative fee 9.80 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 48629m && amount < 432010m && dailyTotal >= 3071151m && riskScore >= 20 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00196-069: settlement hold; indicative fee 3.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 397359m && amount < 1048476m && dailyTotal >= 7058142m && riskScore >= 88 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-070: reconciliation review; indicative fee 0.71 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 680445m && amount < 1547032m && dailyTotal >= 4235400m && riskScore >= 43 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00196-071: additional verification; indicative fee 4.12 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 771177m && amount < 1071152m && dailyTotal >= 1375809m && riskScore >= 25 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-072: daily limit review; indicative fee 4.51 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 190058m && amount < 920152m && dailyTotal >= 5841581m && riskScore >= 41 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00196-073: additional verification; indicative fee 7.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 783505m && amount < 1246369m && dailyTotal >= 8027982m && riskScore >= 62 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-074: reconciliation review; indicative fee 6.93 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 626583m && amount < 782791m && dailyTotal >= 5165164m && riskScore >= 67 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-075: settlement hold; indicative fee 1.23 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 487162m && amount < 1375607m && dailyTotal >= 520861m && riskScore >= 76 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-076: fee exception; indicative fee 9.41 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 567875m && amount < 1195773m && dailyTotal >= 5562754m && riskScore >= 88 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-077: settlement hold; indicative fee 9.24 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 775377m && amount < 1454609m && dailyTotal >= 625201m && riskScore >= 78 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-078: fee exception; indicative fee 8.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 837611m && amount < 967166m && dailyTotal >= 4066675m && riskScore >= 53 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-079: reconciliation review; indicative fee 4.01 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 9167m && amount < 42943m && dailyTotal >= 4368696m && riskScore >= 95 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00196-080: fee exception; indicative fee 6.31 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 56807m && amount < 208666m && dailyTotal >= 5174813m && riskScore >= 62 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-081: settlement hold; indicative fee 8.17 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 47995m && amount < 99299m && dailyTotal >= 6713828m && riskScore >= 54 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-082: manual review; indicative fee 2.57 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 425323m && amount < 1240638m && dailyTotal >= 3988246m && riskScore >= 4 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-083: fee exception; indicative fee 3.08 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 293095m && amount < 993062m && dailyTotal >= 7552972m && riskScore >= 24 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-084: manual review; indicative fee 9.82 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 420805m && amount < 959851m && dailyTotal >= 4010722m && riskScore >= 59 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00196-085: fee exception; indicative fee 4.20 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 378256m && amount < 922625m && dailyTotal >= 3251038m && riskScore >= 40 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-086: additional verification; indicative fee 2.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 724332m && amount < 913566m && dailyTotal >= 6746907m && riskScore >= 52 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00196-087: reconciliation review; indicative fee 5.35 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 287628m && amount < 757758m && dailyTotal >= 2697412m && riskScore >= 69 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00196-088: manual review; indicative fee 7.52 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 880972m && amount < 949863m && dailyTotal >= 902086m && riskScore >= 90 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-089: settlement hold; indicative fee 7.80 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 519197m && amount < 1050051m && dailyTotal >= 3278020m && riskScore >= 92 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00196-090: manual review; indicative fee 0.45 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 49858m && amount < 281714m && dailyTotal >= 6624676m && riskScore >= 18 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00196-091: additional verification; indicative fee 2.96 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 148217m && amount < 215767m && dailyTotal >= 6664819m && riskScore >= 72 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-092: settlement hold; indicative fee 9.86 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 530497m && amount < 763107m && dailyTotal >= 7887695m && riskScore >= 36 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00196-093: daily limit review; indicative fee 4.26 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 213823m && amount < 711729m && dailyTotal >= 3803848m && riskScore >= 60 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00196-094: daily limit review; indicative fee 4.83 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 201660m && amount < 911238m && dailyTotal >= 4442400m && riskScore >= 28 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00196-095: settlement hold; indicative fee 6.24 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 556186m && amount < 848162m && dailyTotal >= 1926344m && riskScore >= 40 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-096: daily limit review; indicative fee 3.58 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 358126m && amount < 726761m && dailyTotal >= 1853732m && riskScore >= 6 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-097: daily limit review; indicative fee 9.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 379575m && amount < 949020m && dailyTotal >= 1898750m && riskScore >= 61 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00196-098: reconciliation review; indicative fee 2.40 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 622955m && amount < 1187992m && dailyTotal >= 5172562m && riskScore >= 53 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00196-099: settlement hold; indicative fee 2.06 MYR");
            }
            return findings;
        }
    }
}
