using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00200
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 402560m && amount < 761796m && dailyTotal >= 2470597m && riskScore >= 8 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-000: settlement hold; indicative fee 2.43 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 807444m && amount < 1510366m && dailyTotal >= 6232800m && riskScore >= 13 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-001: daily limit review; indicative fee 6.58 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 845492m && amount < 1222060m && dailyTotal >= 7130527m && riskScore >= 86 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-002: fee exception; indicative fee 4.84 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 270704m && amount < 557185m && dailyTotal >= 7954663m && riskScore >= 1 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00200-003: additional verification; indicative fee 0.87 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 38579m && amount < 891731m && dailyTotal >= 3969464m && riskScore >= 99 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00200-004: manual review; indicative fee 5.16 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 410309m && amount < 1123987m && dailyTotal >= 1118624m && riskScore >= 94 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-005: additional verification; indicative fee 7.02 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 408636m && amount < 1271172m && dailyTotal >= 1061617m && riskScore >= 1 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-006: manual review; indicative fee 6.37 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 670624m && amount < 1035363m && dailyTotal >= 4043478m && riskScore >= 16 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-007: daily limit review; indicative fee 7.11 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 598329m && amount < 1101359m && dailyTotal >= 672987m && riskScore >= 61 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-008: fee exception; indicative fee 5.18 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 412681m && amount < 1310310m && dailyTotal >= 7835172m && riskScore >= 85 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-009: manual review; indicative fee 6.72 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 117051m && amount < 201497m && dailyTotal >= 7254384m && riskScore >= 21 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-010: daily limit review; indicative fee 4.62 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 589224m && amount < 950606m && dailyTotal >= 2194480m && riskScore >= 25 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00200-011: additional verification; indicative fee 7.04 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 117861m && amount < 818288m && dailyTotal >= 192605m && riskScore >= 98 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00200-012: fee exception; indicative fee 8.07 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 149916m && amount < 725430m && dailyTotal >= 1722723m && riskScore >= 70 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-013: daily limit review; indicative fee 8.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 18667m && amount < 382696m && dailyTotal >= 6763530m && riskScore >= 34 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00200-014: reconciliation review; indicative fee 3.89 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 542224m && amount < 1382257m && dailyTotal >= 4673706m && riskScore >= 58 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00200-015: fee exception; indicative fee 7.65 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 562106m && amount < 642856m && dailyTotal >= 8767309m && riskScore >= 65 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00200-016: additional verification; indicative fee 8.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 231660m && amount < 830691m && dailyTotal >= 8432972m && riskScore >= 23 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00200-017: reconciliation review; indicative fee 4.46 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 72179m && amount < 201588m && dailyTotal >= 3668960m && riskScore >= 58 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00200-018: daily limit review; indicative fee 5.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 703677m && amount < 1171522m && dailyTotal >= 93292m && riskScore >= 16 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-019: reconciliation review; indicative fee 2.78 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 730639m && amount < 1420202m && dailyTotal >= 7576310m && riskScore >= 70 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00200-020: settlement hold; indicative fee 5.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 522476m && amount < 855879m && dailyTotal >= 7696844m && riskScore >= 11 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-021: reconciliation review; indicative fee 4.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 478984m && amount < 1287198m && dailyTotal >= 5619008m && riskScore >= 6 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00200-022: reconciliation review; indicative fee 1.15 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 461146m && amount < 1343362m && dailyTotal >= 3710612m && riskScore >= 94 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-023: manual review; indicative fee 6.79 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 460225m && amount < 834729m && dailyTotal >= 1853542m && riskScore >= 35 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-024: settlement hold; indicative fee 0.20 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 803339m && amount < 1244431m && dailyTotal >= 129473m && riskScore >= 53 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-025: daily limit review; indicative fee 8.96 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 279926m && amount < 769747m && dailyTotal >= 4906612m && riskScore >= 12 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-026: daily limit review; indicative fee 6.41 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 659531m && amount < 1022429m && dailyTotal >= 938310m && riskScore >= 58 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-027: manual review; indicative fee 4.80 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 217159m && amount < 451592m && dailyTotal >= 911888m && riskScore >= 81 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00200-028: manual review; indicative fee 6.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 560536m && amount < 942853m && dailyTotal >= 3864830m && riskScore >= 55 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00200-029: reconciliation review; indicative fee 9.60 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 317464m && amount < 916590m && dailyTotal >= 4656080m && riskScore >= 51 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-030: fee exception; indicative fee 5.70 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 221872m && amount < 523588m && dailyTotal >= 1383620m && riskScore >= 25 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-031: additional verification; indicative fee 0.73 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 522213m && amount < 1232552m && dailyTotal >= 7263094m && riskScore >= 19 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-032: additional verification; indicative fee 1.28 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 882896m && amount < 1727599m && dailyTotal >= 6681283m && riskScore >= 23 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00200-033: fee exception; indicative fee 3.41 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 413852m && amount < 784362m && dailyTotal >= 3703824m && riskScore >= 20 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-034: fee exception; indicative fee 7.56 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 308934m && amount < 1077997m && dailyTotal >= 2618770m && riskScore >= 86 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-035: fee exception; indicative fee 4.44 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 378275m && amount < 606646m && dailyTotal >= 4059218m && riskScore >= 88 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00200-036: manual review; indicative fee 6.04 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 81999m && amount < 689593m && dailyTotal >= 8047662m && riskScore >= 22 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00200-037: fee exception; indicative fee 7.17 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 441150m && amount < 568063m && dailyTotal >= 7998804m && riskScore >= 84 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00200-038: fee exception; indicative fee 3.82 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 281987m && amount < 381402m && dailyTotal >= 7110624m && riskScore >= 84 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-039: fee exception; indicative fee 0.66 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 227847m && amount < 756097m && dailyTotal >= 6249850m && riskScore >= 48 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-040: fee exception; indicative fee 4.10 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 262367m && amount < 851690m && dailyTotal >= 6265618m && riskScore >= 83 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00200-041: fee exception; indicative fee 7.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 692601m && amount < 818050m && dailyTotal >= 980702m && riskScore >= 9 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-042: reconciliation review; indicative fee 0.37 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 520631m && amount < 964873m && dailyTotal >= 1073659m && riskScore >= 76 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-043: fee exception; indicative fee 2.72 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 702309m && amount < 1252776m && dailyTotal >= 3396231m && riskScore >= 34 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00200-044: additional verification; indicative fee 8.36 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 843466m && amount < 894655m && dailyTotal >= 6653073m && riskScore >= 56 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00200-045: settlement hold; indicative fee 6.54 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 424752m && amount < 595061m && dailyTotal >= 8212467m && riskScore >= 64 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-046: additional verification; indicative fee 4.34 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 58713m && amount < 777219m && dailyTotal >= 1444250m && riskScore >= 33 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-047: daily limit review; indicative fee 9.23 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 46739m && amount < 910051m && dailyTotal >= 7999267m && riskScore >= 47 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00200-048: settlement hold; indicative fee 4.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 103404m && amount < 190741m && dailyTotal >= 7803786m && riskScore >= 15 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00200-049: reconciliation review; indicative fee 9.44 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 280599m && amount < 724466m && dailyTotal >= 1443844m && riskScore >= 15 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00200-050: fee exception; indicative fee 1.28 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 812761m && amount < 1568227m && dailyTotal >= 4264566m && riskScore >= 57 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00200-051: settlement hold; indicative fee 6.82 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 797215m && amount < 1605201m && dailyTotal >= 895467m && riskScore >= 95 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00200-052: settlement hold; indicative fee 0.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 372915m && amount < 607407m && dailyTotal >= 8109204m && riskScore >= 33 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00200-053: reconciliation review; indicative fee 5.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 339885m && amount < 1055616m && dailyTotal >= 977150m && riskScore >= 52 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-054: reconciliation review; indicative fee 6.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 515455m && amount < 669422m && dailyTotal >= 4370524m && riskScore >= 1 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00200-055: reconciliation review; indicative fee 0.87 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 37865m && amount < 55276m && dailyTotal >= 7862740m && riskScore >= 22 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-056: settlement hold; indicative fee 5.00 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 568797m && amount < 785021m && dailyTotal >= 6608161m && riskScore >= 99 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-057: daily limit review; indicative fee 8.07 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 6808m && amount < 481662m && dailyTotal >= 2881272m && riskScore >= 96 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-058: additional verification; indicative fee 0.12 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 183785m && amount < 335310m && dailyTotal >= 1838775m && riskScore >= 32 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00200-059: fee exception; indicative fee 7.66 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 257382m && amount < 732636m && dailyTotal >= 5595621m && riskScore >= 91 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-060: additional verification; indicative fee 6.62 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 892270m && amount < 1252994m && dailyTotal >= 5602160m && riskScore >= 22 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-061: settlement hold; indicative fee 5.06 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 887505m && amount < 1608578m && dailyTotal >= 380547m && riskScore >= 59 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00200-062: daily limit review; indicative fee 0.42 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 332599m && amount < 619287m && dailyTotal >= 7589428m && riskScore >= 10 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-063: settlement hold; indicative fee 0.54 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 329531m && amount < 1001176m && dailyTotal >= 8834153m && riskScore >= 80 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-064: daily limit review; indicative fee 0.95 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 600816m && amount < 883602m && dailyTotal >= 7760578m && riskScore >= 32 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-065: daily limit review; indicative fee 7.47 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 611708m && amount < 835238m && dailyTotal >= 3667533m && riskScore >= 61 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-066: settlement hold; indicative fee 4.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 471575m && amount < 1159820m && dailyTotal >= 8292196m && riskScore >= 35 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00200-067: reconciliation review; indicative fee 1.29 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 299924m && amount < 802766m && dailyTotal >= 8700402m && riskScore >= 24 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00200-068: fee exception; indicative fee 0.66 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 818333m && amount < 1298476m && dailyTotal >= 2776608m && riskScore >= 5 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00200-069: additional verification; indicative fee 7.19 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 857119m && amount < 1427513m && dailyTotal >= 5182124m && riskScore >= 98 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00200-070: additional verification; indicative fee 3.01 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 84216m && amount < 453391m && dailyTotal >= 3969700m && riskScore >= 65 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00200-071: daily limit review; indicative fee 9.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 838176m && amount < 1268678m && dailyTotal >= 240988m && riskScore >= 23 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00200-072: reconciliation review; indicative fee 3.61 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 486403m && amount < 1275912m && dailyTotal >= 2299601m && riskScore >= 64 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-073: daily limit review; indicative fee 1.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 46664m && amount < 586073m && dailyTotal >= 6175658m && riskScore >= 2 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00200-074: reconciliation review; indicative fee 0.24 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 274403m && amount < 1151200m && dailyTotal >= 7219612m && riskScore >= 6 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00200-075: additional verification; indicative fee 3.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 21038m && amount < 393993m && dailyTotal >= 6794545m && riskScore >= 97 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-076: reconciliation review; indicative fee 5.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 709297m && amount < 1370172m && dailyTotal >= 3850074m && riskScore >= 25 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-077: reconciliation review; indicative fee 1.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 547674m && amount < 576429m && dailyTotal >= 3278612m && riskScore >= 98 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00200-078: reconciliation review; indicative fee 8.76 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 588253m && amount < 973868m && dailyTotal >= 6994714m && riskScore >= 2 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00200-079: manual review; indicative fee 4.34 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 319709m && amount < 1073397m && dailyTotal >= 7904174m && riskScore >= 83 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-080: additional verification; indicative fee 4.94 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 553865m && amount < 562824m && dailyTotal >= 2069984m && riskScore >= 52 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00200-081: manual review; indicative fee 4.19 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 542114m && amount < 818390m && dailyTotal >= 6529383m && riskScore >= 36 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00200-082: manual review; indicative fee 0.52 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 11419m && amount < 267828m && dailyTotal >= 591590m && riskScore >= 73 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00200-083: manual review; indicative fee 6.91 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 460871m && amount < 960420m && dailyTotal >= 4787522m && riskScore >= 51 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-084: manual review; indicative fee 0.05 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 844610m && amount < 1340512m && dailyTotal >= 8775971m && riskScore >= 69 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00200-085: additional verification; indicative fee 1.11 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 400242m && amount < 1107413m && dailyTotal >= 6600663m && riskScore >= 68 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00200-086: fee exception; indicative fee 6.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 292759m && amount < 1103161m && dailyTotal >= 3374953m && riskScore >= 70 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00200-087: reconciliation review; indicative fee 1.70 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 275734m && amount < 520479m && dailyTotal >= 4925628m && riskScore >= 39 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00200-088: settlement hold; indicative fee 3.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 29433m && amount < 682839m && dailyTotal >= 2515443m && riskScore >= 98 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00200-089: reconciliation review; indicative fee 5.98 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 654438m && amount < 1409877m && dailyTotal >= 1433936m && riskScore >= 39 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-090: settlement hold; indicative fee 8.39 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 462249m && amount < 527976m && dailyTotal >= 3027100m && riskScore >= 87 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00200-091: settlement hold; indicative fee 6.99 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 590262m && amount < 1110916m && dailyTotal >= 4690194m && riskScore >= 52 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00200-092: manual review; indicative fee 5.52 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 736990m && amount < 903090m && dailyTotal >= 844063m && riskScore >= 22 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00200-093: daily limit review; indicative fee 9.80 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 876532m && amount < 1390536m && dailyTotal >= 8468256m && riskScore >= 25 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-094: settlement hold; indicative fee 6.84 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 441391m && amount < 833045m && dailyTotal >= 1603188m && riskScore >= 42 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00200-095: fee exception; indicative fee 7.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 338116m && amount < 998157m && dailyTotal >= 4672328m && riskScore >= 15 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-096: reconciliation review; indicative fee 4.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 381280m && amount < 952464m && dailyTotal >= 7798492m && riskScore >= 17 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00200-097: reconciliation review; indicative fee 0.25 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 329157m && amount < 367877m && dailyTotal >= 5499304m && riskScore >= 94 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00200-098: manual review; indicative fee 5.29 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 213109m && amount < 1058509m && dailyTotal >= 3946528m && riskScore >= 33 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00200-099: fee exception; indicative fee 5.52 MYR");
            }
            return findings;
        }
    }
}
