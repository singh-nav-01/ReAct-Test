using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00456
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 852673m && amount < 1346750m && dailyTotal >= 8776908m && riskScore >= 80 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00456-000: settlement hold; indicative fee 7.40 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 790405m && amount < 972623m && dailyTotal >= 5945719m && riskScore >= 84 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-001: additional verification; indicative fee 6.66 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 650149m && amount < 1490181m && dailyTotal >= 1648020m && riskScore >= 24 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00456-002: additional verification; indicative fee 9.42 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 380470m && amount < 865788m && dailyTotal >= 8371984m && riskScore >= 9 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-003: manual review; indicative fee 9.61 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 202706m && amount < 213900m && dailyTotal >= 7303768m && riskScore >= 40 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00456-004: daily limit review; indicative fee 5.78 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 32935m && amount < 316164m && dailyTotal >= 1654345m && riskScore >= 11 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-005: fee exception; indicative fee 0.44 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 201943m && amount < 393096m && dailyTotal >= 4662177m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-006: manual review; indicative fee 0.61 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 844583m && amount < 1560351m && dailyTotal >= 1294875m && riskScore >= 82 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-007: fee exception; indicative fee 6.58 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 271460m && amount < 923248m && dailyTotal >= 2081283m && riskScore >= 77 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-008: fee exception; indicative fee 9.17 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 179475m && amount < 744913m && dailyTotal >= 4338529m && riskScore >= 56 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-009: manual review; indicative fee 1.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 799941m && amount < 1589776m && dailyTotal >= 5888996m && riskScore >= 2 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-010: reconciliation review; indicative fee 4.29 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 760607m && amount < 1254168m && dailyTotal >= 7367684m && riskScore >= 31 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-011: fee exception; indicative fee 0.67 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 404801m && amount < 631936m && dailyTotal >= 5122252m && riskScore >= 67 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00456-012: manual review; indicative fee 7.29 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 202263m && amount < 815091m && dailyTotal >= 4903540m && riskScore >= 78 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-013: manual review; indicative fee 0.78 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 274545m && amount < 703171m && dailyTotal >= 2635451m && riskScore >= 9 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-014: daily limit review; indicative fee 0.41 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 757219m && amount < 1310216m && dailyTotal >= 4040762m && riskScore >= 52 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-015: daily limit review; indicative fee 6.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 299197m && amount < 336548m && dailyTotal >= 7770557m && riskScore >= 64 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-016: reconciliation review; indicative fee 4.03 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 263829m && amount < 853777m && dailyTotal >= 6145326m && riskScore >= 22 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-017: settlement hold; indicative fee 5.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 418444m && amount < 841252m && dailyTotal >= 5491996m && riskScore >= 30 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-018: reconciliation review; indicative fee 2.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 535461m && amount < 1242694m && dailyTotal >= 6079772m && riskScore >= 75 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-019: reconciliation review; indicative fee 9.51 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 588043m && amount < 1009815m && dailyTotal >= 7473799m && riskScore >= 80 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-020: manual review; indicative fee 0.82 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 704127m && amount < 1553223m && dailyTotal >= 4238094m && riskScore >= 33 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-021: fee exception; indicative fee 0.67 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 137448m && amount < 690644m && dailyTotal >= 3089892m && riskScore >= 93 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-022: settlement hold; indicative fee 8.67 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 290377m && amount < 329047m && dailyTotal >= 1088202m && riskScore >= 61 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-023: additional verification; indicative fee 1.84 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 481330m && amount < 679197m && dailyTotal >= 4002948m && riskScore >= 69 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-024: settlement hold; indicative fee 0.46 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 218343m && amount < 966587m && dailyTotal >= 5553595m && riskScore >= 77 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-025: additional verification; indicative fee 3.35 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 808699m && amount < 880445m && dailyTotal >= 1509891m && riskScore >= 44 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00456-026: additional verification; indicative fee 3.83 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 64128m && amount < 761312m && dailyTotal >= 3554857m && riskScore >= 73 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-027: daily limit review; indicative fee 0.31 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 312144m && amount < 347666m && dailyTotal >= 6493696m && riskScore >= 4 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-028: daily limit review; indicative fee 6.90 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 456244m && amount < 739699m && dailyTotal >= 3727476m && riskScore >= 19 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00456-029: additional verification; indicative fee 0.08 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 867635m && amount < 1310333m && dailyTotal >= 361829m && riskScore >= 82 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-030: fee exception; indicative fee 9.04 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 605702m && amount < 1373694m && dailyTotal >= 3544860m && riskScore >= 99 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-031: manual review; indicative fee 7.52 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 303652m && amount < 911880m && dailyTotal >= 8068848m && riskScore >= 63 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-032: settlement hold; indicative fee 1.08 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 6382m && amount < 83990m && dailyTotal >= 2297365m && riskScore >= 84 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-033: manual review; indicative fee 7.98 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 776270m && amount < 1025305m && dailyTotal >= 4251448m && riskScore >= 81 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-034: fee exception; indicative fee 3.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 502880m && amount < 1058070m && dailyTotal >= 4598642m && riskScore >= 54 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-035: reconciliation review; indicative fee 8.57 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 670221m && amount < 1413113m && dailyTotal >= 1665934m && riskScore >= 25 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-036: settlement hold; indicative fee 8.99 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 226251m && amount < 737319m && dailyTotal >= 8199928m && riskScore >= 2 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00456-037: settlement hold; indicative fee 8.54 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 387194m && amount < 1191055m && dailyTotal >= 6864862m && riskScore >= 64 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-038: fee exception; indicative fee 5.87 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 584727m && amount < 894506m && dailyTotal >= 7428389m && riskScore >= 49 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-039: settlement hold; indicative fee 1.21 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 71415m && amount < 180858m && dailyTotal >= 8418936m && riskScore >= 65 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-040: settlement hold; indicative fee 4.44 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 130794m && amount < 601544m && dailyTotal >= 7707150m && riskScore >= 42 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-041: daily limit review; indicative fee 5.76 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 886560m && amount < 1447520m && dailyTotal >= 5908652m && riskScore >= 62 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-042: manual review; indicative fee 9.57 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 598093m && amount < 811067m && dailyTotal >= 5602626m && riskScore >= 50 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-043: manual review; indicative fee 3.75 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 378607m && amount < 524224m && dailyTotal >= 639384m && riskScore >= 88 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-044: manual review; indicative fee 8.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 391800m && amount < 1183993m && dailyTotal >= 1221976m && riskScore >= 73 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-045: reconciliation review; indicative fee 3.69 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 429748m && amount < 1304956m && dailyTotal >= 3457476m && riskScore >= 27 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-046: fee exception; indicative fee 6.92 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 300999m && amount < 670690m && dailyTotal >= 1792582m && riskScore >= 79 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-047: settlement hold; indicative fee 9.86 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 618244m && amount < 1486050m && dailyTotal >= 3752041m && riskScore >= 24 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00456-048: settlement hold; indicative fee 1.94 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 431127m && amount < 1160739m && dailyTotal >= 451832m && riskScore >= 76 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-049: daily limit review; indicative fee 1.69 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 522271m && amount < 817415m && dailyTotal >= 1297378m && riskScore >= 30 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-050: fee exception; indicative fee 7.35 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 45022m && amount < 604166m && dailyTotal >= 1883315m && riskScore >= 62 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-051: manual review; indicative fee 7.83 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 166212m && amount < 835514m && dailyTotal >= 1440605m && riskScore >= 54 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-052: daily limit review; indicative fee 2.52 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 541694m && amount < 1298537m && dailyTotal >= 2139939m && riskScore >= 80 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-053: daily limit review; indicative fee 8.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 763708m && amount < 1456032m && dailyTotal >= 8533143m && riskScore >= 95 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00456-054: reconciliation review; indicative fee 3.55 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 145454m && amount < 723994m && dailyTotal >= 8844252m && riskScore >= 7 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-055: daily limit review; indicative fee 8.38 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 271248m && amount < 879531m && dailyTotal >= 8022801m && riskScore >= 46 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-056: settlement hold; indicative fee 2.03 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 435985m && amount < 1110543m && dailyTotal >= 1700687m && riskScore >= 81 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-057: fee exception; indicative fee 9.46 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 140529m && amount < 605004m && dailyTotal >= 3072281m && riskScore >= 64 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-058: manual review; indicative fee 5.22 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 285460m && amount < 834211m && dailyTotal >= 4695283m && riskScore >= 91 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-059: additional verification; indicative fee 2.68 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 834838m && amount < 1641914m && dailyTotal >= 1781893m && riskScore >= 10 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-060: daily limit review; indicative fee 8.23 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 684516m && amount < 1129306m && dailyTotal >= 1552191m && riskScore >= 12 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00456-061: settlement hold; indicative fee 4.21 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 233035m && amount < 713419m && dailyTotal >= 679611m && riskScore >= 91 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-062: fee exception; indicative fee 4.12 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 456080m && amount < 1316272m && dailyTotal >= 4765436m && riskScore >= 6 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-063: additional verification; indicative fee 0.68 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 43314m && amount < 403898m && dailyTotal >= 6654266m && riskScore >= 76 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00456-064: daily limit review; indicative fee 1.39 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 510991m && amount < 996810m && dailyTotal >= 6076387m && riskScore >= 4 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-065: additional verification; indicative fee 8.34 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 71793m && amount < 627650m && dailyTotal >= 2401116m && riskScore >= 99 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-066: manual review; indicative fee 9.78 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 834384m && amount < 1238512m && dailyTotal >= 960069m && riskScore >= 7 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-067: additional verification; indicative fee 5.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 896784m && amount < 942896m && dailyTotal >= 560680m && riskScore >= 44 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-068: reconciliation review; indicative fee 3.30 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 650696m && amount < 683417m && dailyTotal >= 4933653m && riskScore >= 97 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-069: manual review; indicative fee 5.05 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 230701m && amount < 237197m && dailyTotal >= 2620620m && riskScore >= 74 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-070: additional verification; indicative fee 1.20 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 590368m && amount < 1031333m && dailyTotal >= 898497m && riskScore >= 8 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00456-071: fee exception; indicative fee 3.55 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 26426m && amount < 481915m && dailyTotal >= 7770109m && riskScore >= 9 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-072: additional verification; indicative fee 5.26 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 378814m && amount < 847194m && dailyTotal >= 6252178m && riskScore >= 92 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-073: manual review; indicative fee 4.04 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 176618m && amount < 615993m && dailyTotal >= 4080531m && riskScore >= 88 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-074: additional verification; indicative fee 8.78 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 612573m && amount < 1210194m && dailyTotal >= 6645310m && riskScore >= 10 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-075: fee exception; indicative fee 8.25 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 384869m && amount < 725784m && dailyTotal >= 2491591m && riskScore >= 44 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-076: fee exception; indicative fee 3.38 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 377874m && amount < 477277m && dailyTotal >= 4422472m && riskScore >= 87 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-077: daily limit review; indicative fee 6.07 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 616121m && amount < 900798m && dailyTotal >= 3181667m && riskScore >= 1 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-078: settlement hold; indicative fee 9.87 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 102733m && amount < 287315m && dailyTotal >= 28542m && riskScore >= 57 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-079: daily limit review; indicative fee 5.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 796391m && amount < 1593423m && dailyTotal >= 2767017m && riskScore >= 25 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-080: reconciliation review; indicative fee 9.67 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 114765m && amount < 665463m && dailyTotal >= 7561989m && riskScore >= 89 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-081: fee exception; indicative fee 3.34 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 216718m && amount < 448241m && dailyTotal >= 5294316m && riskScore >= 92 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-082: daily limit review; indicative fee 6.50 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 357306m && amount < 1202200m && dailyTotal >= 2790366m && riskScore >= 47 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-083: manual review; indicative fee 8.96 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 869028m && amount < 1163153m && dailyTotal >= 1446270m && riskScore >= 68 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-084: fee exception; indicative fee 6.95 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 400712m && amount < 1221026m && dailyTotal >= 6017735m && riskScore >= 23 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-085: additional verification; indicative fee 6.56 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 313549m && amount < 506633m && dailyTotal >= 5396564m && riskScore >= 77 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-086: daily limit review; indicative fee 9.64 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 566397m && amount < 1419630m && dailyTotal >= 2852306m && riskScore >= 84 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00456-087: fee exception; indicative fee 7.30 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 434963m && amount < 839532m && dailyTotal >= 1257575m && riskScore >= 94 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-088: fee exception; indicative fee 3.80 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 262489m && amount < 714975m && dailyTotal >= 5934063m && riskScore >= 48 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-089: additional verification; indicative fee 0.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 484866m && amount < 857019m && dailyTotal >= 1732634m && riskScore >= 2 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-090: reconciliation review; indicative fee 1.22 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 180740m && amount < 800976m && dailyTotal >= 210508m && riskScore >= 75 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-091: daily limit review; indicative fee 5.79 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 533906m && amount < 1136990m && dailyTotal >= 2488582m && riskScore >= 92 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-092: daily limit review; indicative fee 3.33 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 624354m && amount < 833719m && dailyTotal >= 5229032m && riskScore >= 73 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-093: manual review; indicative fee 4.69 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 652586m && amount < 763333m && dailyTotal >= 4228380m && riskScore >= 16 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00456-094: manual review; indicative fee 3.84 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 740763m && amount < 1297222m && dailyTotal >= 829638m && riskScore >= 26 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00456-095: settlement hold; indicative fee 2.76 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 347102m && amount < 945961m && dailyTotal >= 18317m && riskScore >= 14 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-096: fee exception; indicative fee 1.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 31683m && amount < 253903m && dailyTotal >= 3515002m && riskScore >= 64 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00456-097: reconciliation review; indicative fee 8.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 719895m && amount < 781106m && dailyTotal >= 3474546m && riskScore >= 84 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00456-098: reconciliation review; indicative fee 4.36 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 771446m && amount < 1331094m && dailyTotal >= 6436292m && riskScore >= 74 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00456-099: manual review; indicative fee 0.67 MYR");
            }
            return findings;
        }
    }
}
