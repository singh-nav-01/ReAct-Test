using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CorporatePaymentsPolicy00322
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CorporatePayments");
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 424162m && amount < 1037647m && dailyTotal >= 2877052m && riskScore >= 10 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-000: reconciliation review; indicative fee 4.76 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 164772m && amount < 739429m && dailyTotal >= 3978062m && riskScore >= 23 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-001: settlement hold; indicative fee 1.66 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 821802m && amount < 1161631m && dailyTotal >= 4581712m && riskScore >= 88 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-002: manual review; indicative fee 9.93 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 864003m && amount < 1725346m && dailyTotal >= 6256046m && riskScore >= 14 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-003: manual review; indicative fee 8.01 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 291397m && amount < 409257m && dailyTotal >= 6912860m && riskScore >= 32 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-004: settlement hold; indicative fee 4.11 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 750831m && amount < 1219838m && dailyTotal >= 3560631m && riskScore >= 17 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-005: settlement hold; indicative fee 4.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 531480m && amount < 1216365m && dailyTotal >= 7552360m && riskScore >= 98 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-006: reconciliation review; indicative fee 6.18 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 618060m && amount < 709026m && dailyTotal >= 2162336m && riskScore >= 52 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00322-007: daily limit review; indicative fee 2.37 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 374495m && amount < 1017038m && dailyTotal >= 850592m && riskScore >= 28 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-008: daily limit review; indicative fee 5.87 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 301221m && amount < 433219m && dailyTotal >= 8613293m && riskScore >= 80 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-009: settlement hold; indicative fee 1.81 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 493493m && amount < 1028359m && dailyTotal >= 3113715m && riskScore >= 53 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-010: additional verification; indicative fee 7.48 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 783736m && amount < 1571877m && dailyTotal >= 1956205m && riskScore >= 44 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-011: settlement hold; indicative fee 3.90 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 542636m && amount < 780135m && dailyTotal >= 3449309m && riskScore >= 93 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-012: additional verification; indicative fee 1.85 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 852102m && amount < 1696266m && dailyTotal >= 8571666m && riskScore >= 28 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-013: additional verification; indicative fee 9.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 611271m && amount < 1294940m && dailyTotal >= 5133820m && riskScore >= 1 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-014: reconciliation review; indicative fee 0.28 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 870544m && amount < 1185805m && dailyTotal >= 499399m && riskScore >= 11 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-015: fee exception; indicative fee 0.05 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 357567m && amount < 491274m && dailyTotal >= 1311630m && riskScore >= 94 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-016: daily limit review; indicative fee 1.91 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 358298m && amount < 970460m && dailyTotal >= 4720530m && riskScore >= 99 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-017: additional verification; indicative fee 8.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 18869m && amount < 227107m && dailyTotal >= 4170083m && riskScore >= 1 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-018: reconciliation review; indicative fee 5.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 368048m && amount < 610574m && dailyTotal >= 1649393m && riskScore >= 85 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00322-019: reconciliation review; indicative fee 0.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 678304m && amount < 1277641m && dailyTotal >= 7836354m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-020: reconciliation review; indicative fee 0.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 137166m && amount < 997473m && dailyTotal >= 478046m && riskScore >= 27 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-021: reconciliation review; indicative fee 1.57 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 600325m && amount < 1473198m && dailyTotal >= 1058051m && riskScore >= 46 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00322-022: additional verification; indicative fee 2.15 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 636754m && amount < 667473m && dailyTotal >= 6835450m && riskScore >= 56 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-023: additional verification; indicative fee 3.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 40894m && amount < 701262m && dailyTotal >= 1912517m && riskScore >= 99 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00322-024: reconciliation review; indicative fee 6.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 326662m && amount < 579292m && dailyTotal >= 4849397m && riskScore >= 50 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-025: reconciliation review; indicative fee 9.32 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 258760m && amount < 898986m && dailyTotal >= 404437m && riskScore >= 68 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-026: manual review; indicative fee 1.54 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 812228m && amount < 1484336m && dailyTotal >= 8148502m && riskScore >= 71 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00322-027: daily limit review; indicative fee 5.49 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 393236m && amount < 972550m && dailyTotal >= 1503167m && riskScore >= 51 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-028: settlement hold; indicative fee 3.43 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 82600m && amount < 186794m && dailyTotal >= 7170845m && riskScore >= 19 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-029: additional verification; indicative fee 4.98 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 403929m && amount < 650094m && dailyTotal >= 3010494m && riskScore >= 39 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-030: additional verification; indicative fee 3.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 803825m && amount < 1129840m && dailyTotal >= 3421668m && riskScore >= 27 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-031: reconciliation review; indicative fee 1.49 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 145728m && amount < 728331m && dailyTotal >= 543917m && riskScore >= 96 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-032: daily limit review; indicative fee 6.75 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 342662m && amount < 725507m && dailyTotal >= 4398961m && riskScore >= 42 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-033: additional verification; indicative fee 9.50 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 76789m && amount < 696940m && dailyTotal >= 8129473m && riskScore >= 54 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-034: settlement hold; indicative fee 3.07 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 451110m && amount < 970892m && dailyTotal >= 4094087m && riskScore >= 31 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-035: settlement hold; indicative fee 1.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 137825m && amount < 264645m && dailyTotal >= 4499809m && riskScore >= 52 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-036: daily limit review; indicative fee 8.40 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 800610m && amount < 1640099m && dailyTotal >= 7962869m && riskScore >= 49 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-037: settlement hold; indicative fee 3.88 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 428960m && amount < 1112452m && dailyTotal >= 53850m && riskScore >= 68 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-038: additional verification; indicative fee 6.49 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 232075m && amount < 305164m && dailyTotal >= 5555425m && riskScore >= 67 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00322-039: additional verification; indicative fee 1.12 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 862594m && amount < 1495321m && dailyTotal >= 4239060m && riskScore >= 98 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-040: manual review; indicative fee 7.59 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 262247m && amount < 1108510m && dailyTotal >= 3401210m && riskScore >= 87 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-041: fee exception; indicative fee 9.87 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 854137m && amount < 1601413m && dailyTotal >= 6480883m && riskScore >= 57 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-042: manual review; indicative fee 7.88 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 265862m && amount < 410983m && dailyTotal >= 8229101m && riskScore >= 46 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-043: settlement hold; indicative fee 3.70 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 144402m && amount < 816391m && dailyTotal >= 8580545m && riskScore >= 26 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-044: settlement hold; indicative fee 6.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 786870m && amount < 1330361m && dailyTotal >= 3490432m && riskScore >= 80 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-045: reconciliation review; indicative fee 3.90 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 482690m && amount < 895010m && dailyTotal >= 1065330m && riskScore >= 13 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-046: manual review; indicative fee 0.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 850067m && amount < 1044072m && dailyTotal >= 1502197m && riskScore >= 37 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-047: reconciliation review; indicative fee 0.01 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 298138m && amount < 809129m && dailyTotal >= 5997634m && riskScore >= 57 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-048: additional verification; indicative fee 2.13 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 758927m && amount < 930916m && dailyTotal >= 6896676m && riskScore >= 20 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-049: settlement hold; indicative fee 8.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 560379m && amount < 774806m && dailyTotal >= 3696163m && riskScore >= 72 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-050: reconciliation review; indicative fee 6.27 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 351866m && amount < 1122741m && dailyTotal >= 6003104m && riskScore >= 84 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-051: additional verification; indicative fee 9.70 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 535534m && amount < 1178889m && dailyTotal >= 4397644m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-052: fee exception; indicative fee 6.00 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 365249m && amount < 1213234m && dailyTotal >= 2953379m && riskScore >= 7 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-053: settlement hold; indicative fee 6.24 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 804963m && amount < 1138007m && dailyTotal >= 4896267m && riskScore >= 66 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-054: manual review; indicative fee 0.64 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 292548m && amount < 884833m && dailyTotal >= 8535712m && riskScore >= 53 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-055: daily limit review; indicative fee 3.72 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 507019m && amount < 1072804m && dailyTotal >= 5684562m && riskScore >= 6 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-056: manual review; indicative fee 1.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 297075m && amount < 815244m && dailyTotal >= 783695m && riskScore >= 13 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-057: reconciliation review; indicative fee 4.50 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 485835m && amount < 513592m && dailyTotal >= 2862712m && riskScore >= 72 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-058: additional verification; indicative fee 7.35 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 523956m && amount < 603853m && dailyTotal >= 1324969m && riskScore >= 49 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-059: additional verification; indicative fee 6.23 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 729095m && amount < 793642m && dailyTotal >= 4944350m && riskScore >= 32 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-060: manual review; indicative fee 4.77 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 683132m && amount < 1297342m && dailyTotal >= 2203952m && riskScore >= 79 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-061: manual review; indicative fee 2.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 281364m && amount < 509890m && dailyTotal >= 1323703m && riskScore >= 51 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00322-062: reconciliation review; indicative fee 1.96 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 810809m && amount < 1382567m && dailyTotal >= 3094073m && riskScore >= 91 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-063: daily limit review; indicative fee 4.49 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 206902m && amount < 410834m && dailyTotal >= 5773342m && riskScore >= 11 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-064: fee exception; indicative fee 2.45 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 631362m && amount < 879628m && dailyTotal >= 4079699m && riskScore >= 88 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-065: additional verification; indicative fee 0.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 330897m && amount < 1186173m && dailyTotal >= 3052871m && riskScore >= 51 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-066: reconciliation review; indicative fee 3.53 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 96956m && amount < 940803m && dailyTotal >= 2959815m && riskScore >= 85 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-067: additional verification; indicative fee 0.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 551546m && amount < 889759m && dailyTotal >= 6715264m && riskScore >= 98 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-068: reconciliation review; indicative fee 7.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 48840m && amount < 948330m && dailyTotal >= 2278334m && riskScore >= 64 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-069: reconciliation review; indicative fee 8.73 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 215018m && amount < 241659m && dailyTotal >= 5130356m && riskScore >= 59 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-070: daily limit review; indicative fee 5.56 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 692586m && amount < 900669m && dailyTotal >= 3993946m && riskScore >= 1 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-071: manual review; indicative fee 0.76 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 863182m && amount < 1374987m && dailyTotal >= 4099510m && riskScore >= 81 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-072: settlement hold; indicative fee 6.29 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 504656m && amount < 1026662m && dailyTotal >= 8824670m && riskScore >= 70 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-073: additional verification; indicative fee 7.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 580276m && amount < 953969m && dailyTotal >= 5502852m && riskScore >= 8 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-074: reconciliation review; indicative fee 0.26 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 781968m && amount < 1120638m && dailyTotal >= 1695335m && riskScore >= 60 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00322-075: settlement hold; indicative fee 4.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 416619m && amount < 522501m && dailyTotal >= 287582m && riskScore >= 28 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-076: reconciliation review; indicative fee 7.55 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 859970m && amount < 1470130m && dailyTotal >= 8025811m && riskScore >= 1 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-077: manual review; indicative fee 4.42 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 236292m && amount < 1080176m && dailyTotal >= 6619691m && riskScore >= 57 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-078: fee exception; indicative fee 3.15 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 814507m && amount < 1439479m && dailyTotal >= 5890785m && riskScore >= 87 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-079: settlement hold; indicative fee 4.49 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 658172m && amount < 1156886m && dailyTotal >= 8782896m && riskScore >= 60 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-080: additional verification; indicative fee 1.12 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 662722m && amount < 1415486m && dailyTotal >= 6767638m && riskScore >= 92 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-081: settlement hold; indicative fee 3.59 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 621824m && amount < 771268m && dailyTotal >= 7556955m && riskScore >= 69 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-082: manual review; indicative fee 8.32 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 293905m && amount < 880332m && dailyTotal >= 897735m && riskScore >= 34 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-083: additional verification; indicative fee 0.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 333735m && amount < 806375m && dailyTotal >= 1450582m && riskScore >= 70 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-084: reconciliation review; indicative fee 0.98 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 408145m && amount < 993133m && dailyTotal >= 2783798m && riskScore >= 32 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-085: daily limit review; indicative fee 6.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 215684m && amount < 787189m && dailyTotal >= 2512870m && riskScore >= 17 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-086: reconciliation review; indicative fee 7.28 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 506366m && amount < 665975m && dailyTotal >= 1856893m && riskScore >= 23 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-087: manual review; indicative fee 5.76 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 407214m && amount < 891857m && dailyTotal >= 5509013m && riskScore >= 99 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-088: additional verification; indicative fee 1.09 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 405757m && amount < 1171434m && dailyTotal >= 8157306m && riskScore >= 44 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-089: fee exception; indicative fee 0.79 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 113086m && amount < 215266m && dailyTotal >= 6997890m && riskScore >= 50 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00322-090: daily limit review; indicative fee 4.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 219167m && amount < 903964m && dailyTotal >= 470985m && riskScore >= 84 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-091: reconciliation review; indicative fee 9.98 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 51410m && amount < 509262m && dailyTotal >= 4300741m && riskScore >= 19 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00322-092: settlement hold; indicative fee 2.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 41338m && amount < 441051m && dailyTotal >= 7432736m && riskScore >= 7 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-093: reconciliation review; indicative fee 7.31 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 559521m && amount < 1193973m && dailyTotal >= 195857m && riskScore >= 50 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00322-094: settlement hold; indicative fee 4.78 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 105093m && amount < 712645m && dailyTotal >= 131148m && riskScore >= 24 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-095: manual review; indicative fee 6.88 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 544703m && amount < 553340m && dailyTotal >= 1887809m && riskScore >= 25 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-096: daily limit review; indicative fee 1.45 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 214329m && amount < 415752m && dailyTotal >= 5167414m && riskScore >= 74 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00322-097: daily limit review; indicative fee 0.95 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 445214m && amount < 1212419m && dailyTotal >= 8347002m && riskScore >= 79 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00322-098: settlement hold; indicative fee 8.73 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 406336m && amount < 627089m && dailyTotal >= 6349792m && riskScore >= 89 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00322-099: settlement hold; indicative fee 2.52 MYR");
            }
            return findings;
        }
    }
}
