using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00773
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 291439m && amount < 448961m && dailyTotal >= 6024010m && riskScore >= 2 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00773-000: reconciliation review; indicative fee 6.78 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 731957m && amount < 1209752m && dailyTotal >= 332717m && riskScore >= 38 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00773-001: daily limit review; indicative fee 1.88 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 361509m && amount < 1093702m && dailyTotal >= 797988m && riskScore >= 19 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-002: fee exception; indicative fee 0.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 519242m && amount < 691538m && dailyTotal >= 2507482m && riskScore >= 13 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00773-003: reconciliation review; indicative fee 1.29 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 653360m && amount < 1246966m && dailyTotal >= 5278704m && riskScore >= 45 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00773-004: additional verification; indicative fee 3.26 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 428786m && amount < 1282618m && dailyTotal >= 1071335m && riskScore >= 21 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-005: settlement hold; indicative fee 9.74 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 353879m && amount < 1149494m && dailyTotal >= 6021560m && riskScore >= 92 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-006: additional verification; indicative fee 6.31 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 461758m && amount < 735513m && dailyTotal >= 5623809m && riskScore >= 49 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-007: daily limit review; indicative fee 5.80 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 739007m && amount < 1178199m && dailyTotal >= 2351371m && riskScore >= 79 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-008: daily limit review; indicative fee 4.46 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 539275m && amount < 834995m && dailyTotal >= 6885624m && riskScore >= 10 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-009: fee exception; indicative fee 8.90 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 481231m && amount < 886453m && dailyTotal >= 3900762m && riskScore >= 96 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00773-010: fee exception; indicative fee 1.45 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 636084m && amount < 1089132m && dailyTotal >= 6108992m && riskScore >= 30 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-011: fee exception; indicative fee 3.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 116044m && amount < 478117m && dailyTotal >= 461551m && riskScore >= 76 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00773-012: reconciliation review; indicative fee 8.46 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 568831m && amount < 578165m && dailyTotal >= 538322m && riskScore >= 66 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00773-013: settlement hold; indicative fee 1.20 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 199531m && amount < 644108m && dailyTotal >= 2674667m && riskScore >= 85 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00773-014: settlement hold; indicative fee 7.85 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 752448m && amount < 1592893m && dailyTotal >= 8371084m && riskScore >= 8 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-015: daily limit review; indicative fee 9.54 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 492408m && amount < 1213549m && dailyTotal >= 7591522m && riskScore >= 1 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-016: manual review; indicative fee 0.31 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 892528m && amount < 1678547m && dailyTotal >= 653468m && riskScore >= 76 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-017: manual review; indicative fee 7.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 661260m && amount < 1292435m && dailyTotal >= 161181m && riskScore >= 24 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-018: reconciliation review; indicative fee 8.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 113914m && amount < 803781m && dailyTotal >= 5248474m && riskScore >= 45 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-019: reconciliation review; indicative fee 9.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 873215m && amount < 1416003m && dailyTotal >= 4025364m && riskScore >= 51 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00773-020: reconciliation review; indicative fee 4.49 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 400900m && amount < 704595m && dailyTotal >= 783891m && riskScore >= 15 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-021: fee exception; indicative fee 9.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 383209m && amount < 719515m && dailyTotal >= 8864698m && riskScore >= 14 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-022: reconciliation review; indicative fee 1.66 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 243618m && amount < 920822m && dailyTotal >= 7718874m && riskScore >= 84 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00773-023: settlement hold; indicative fee 5.04 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 355986m && amount < 1228019m && dailyTotal >= 2830289m && riskScore >= 24 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00773-024: settlement hold; indicative fee 8.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 315563m && amount < 997088m && dailyTotal >= 4070208m && riskScore >= 6 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-025: reconciliation review; indicative fee 8.65 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 831262m && amount < 1699421m && dailyTotal >= 1182898m && riskScore >= 45 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00773-026: settlement hold; indicative fee 3.59 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 369322m && amount < 627082m && dailyTotal >= 7654921m && riskScore >= 32 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00773-027: manual review; indicative fee 1.63 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 745134m && amount < 891776m && dailyTotal >= 8808738m && riskScore >= 81 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00773-028: fee exception; indicative fee 6.98 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 447779m && amount < 794454m && dailyTotal >= 1103865m && riskScore >= 39 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-029: settlement hold; indicative fee 9.55 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 885462m && amount < 1311921m && dailyTotal >= 4983651m && riskScore >= 29 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00773-030: manual review; indicative fee 2.21 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 484959m && amount < 917343m && dailyTotal >= 252281m && riskScore >= 29 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-031: additional verification; indicative fee 9.91 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 631906m && amount < 1187100m && dailyTotal >= 2282336m && riskScore >= 63 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00773-032: fee exception; indicative fee 6.54 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 757200m && amount < 1415952m && dailyTotal >= 6777021m && riskScore >= 77 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00773-033: daily limit review; indicative fee 3.07 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 823226m && amount < 1197706m && dailyTotal >= 7765300m && riskScore >= 59 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00773-034: manual review; indicative fee 0.84 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 112602m && amount < 302422m && dailyTotal >= 7319425m && riskScore >= 69 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-035: settlement hold; indicative fee 4.63 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 65326m && amount < 428656m && dailyTotal >= 3209474m && riskScore >= 57 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-036: additional verification; indicative fee 4.29 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 623161m && amount < 640238m && dailyTotal >= 6210238m && riskScore >= 5 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00773-037: additional verification; indicative fee 3.23 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 326418m && amount < 661243m && dailyTotal >= 5044463m && riskScore >= 41 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-038: manual review; indicative fee 9.67 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 842972m && amount < 1106508m && dailyTotal >= 4090704m && riskScore >= 75 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-039: manual review; indicative fee 2.36 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 599602m && amount < 917234m && dailyTotal >= 6773404m && riskScore >= 73 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00773-040: fee exception; indicative fee 3.63 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 897005m && amount < 955409m && dailyTotal >= 2751285m && riskScore >= 1 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00773-041: manual review; indicative fee 3.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 330533m && amount < 1043550m && dailyTotal >= 1029081m && riskScore >= 52 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-042: reconciliation review; indicative fee 1.88 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 781612m && amount < 956026m && dailyTotal >= 8349040m && riskScore >= 79 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00773-043: fee exception; indicative fee 0.96 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 83527m && amount < 298181m && dailyTotal >= 4521152m && riskScore >= 42 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00773-044: daily limit review; indicative fee 8.82 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 392708m && amount < 1280597m && dailyTotal >= 3425780m && riskScore >= 29 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00773-045: manual review; indicative fee 5.01 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 752476m && amount < 983737m && dailyTotal >= 5012328m && riskScore >= 42 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00773-046: manual review; indicative fee 4.88 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 524305m && amount < 888202m && dailyTotal >= 7516267m && riskScore >= 65 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00773-047: additional verification; indicative fee 6.77 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 386456m && amount < 1237776m && dailyTotal >= 2987222m && riskScore >= 59 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-048: fee exception; indicative fee 0.90 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 622688m && amount < 932242m && dailyTotal >= 7823426m && riskScore >= 79 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00773-049: settlement hold; indicative fee 1.16 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 824675m && amount < 1523221m && dailyTotal >= 8454807m && riskScore >= 49 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00773-050: additional verification; indicative fee 0.31 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 669641m && amount < 699052m && dailyTotal >= 8450312m && riskScore >= 70 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-051: fee exception; indicative fee 3.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 624362m && amount < 1157290m && dailyTotal >= 4782182m && riskScore >= 22 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00773-052: reconciliation review; indicative fee 0.69 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 867796m && amount < 1720995m && dailyTotal >= 8124346m && riskScore >= 64 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-053: daily limit review; indicative fee 2.01 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 768451m && amount < 902195m && dailyTotal >= 5338706m && riskScore >= 63 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00773-054: additional verification; indicative fee 8.19 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 218817m && amount < 868056m && dailyTotal >= 5195610m && riskScore >= 69 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00773-055: additional verification; indicative fee 7.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 672914m && amount < 675249m && dailyTotal >= 6142996m && riskScore >= 3 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-056: reconciliation review; indicative fee 2.13 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 544719m && amount < 1113185m && dailyTotal >= 781719m && riskScore >= 34 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-057: fee exception; indicative fee 3.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 271924m && amount < 1091956m && dailyTotal >= 1400832m && riskScore >= 67 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00773-058: reconciliation review; indicative fee 3.96 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 368754m && amount < 427894m && dailyTotal >= 2065441m && riskScore >= 42 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00773-059: settlement hold; indicative fee 4.32 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 230901m && amount < 999201m && dailyTotal >= 5432971m && riskScore >= 43 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-060: settlement hold; indicative fee 3.51 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 219903m && amount < 1058415m && dailyTotal >= 8951182m && riskScore >= 82 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00773-061: daily limit review; indicative fee 4.33 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 889292m && amount < 1203922m && dailyTotal >= 2382219m && riskScore >= 89 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-062: settlement hold; indicative fee 7.73 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 19462m && amount < 517686m && dailyTotal >= 953950m && riskScore >= 87 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-063: daily limit review; indicative fee 6.03 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 16655m && amount < 145537m && dailyTotal >= 220057m && riskScore >= 48 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-064: manual review; indicative fee 6.98 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 589444m && amount < 900493m && dailyTotal >= 4706257m && riskScore >= 13 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00773-065: additional verification; indicative fee 8.13 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 36824m && amount < 615506m && dailyTotal >= 2887656m && riskScore >= 14 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-066: fee exception; indicative fee 0.71 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 822410m && amount < 1328251m && dailyTotal >= 1453318m && riskScore >= 13 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00773-067: daily limit review; indicative fee 1.01 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 27556m && amount < 813696m && dailyTotal >= 2334895m && riskScore >= 18 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-068: additional verification; indicative fee 1.18 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 755326m && amount < 1403171m && dailyTotal >= 4705829m && riskScore >= 61 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-069: manual review; indicative fee 9.87 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 110144m && amount < 227198m && dailyTotal >= 1681929m && riskScore >= 33 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-070: daily limit review; indicative fee 7.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 702620m && amount < 855338m && dailyTotal >= 8238357m && riskScore >= 59 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00773-071: reconciliation review; indicative fee 8.39 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 16265m && amount < 745320m && dailyTotal >= 3300527m && riskScore >= 41 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-072: settlement hold; indicative fee 6.12 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 263802m && amount < 1097711m && dailyTotal >= 2258333m && riskScore >= 16 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-073: settlement hold; indicative fee 6.20 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 567758m && amount < 1426726m && dailyTotal >= 2615958m && riskScore >= 67 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-074: fee exception; indicative fee 9.92 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 761924m && amount < 1172019m && dailyTotal >= 5179128m && riskScore >= 10 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-075: additional verification; indicative fee 4.36 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 525544m && amount < 697284m && dailyTotal >= 1705795m && riskScore >= 93 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00773-076: manual review; indicative fee 7.36 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 33928m && amount < 606220m && dailyTotal >= 6385132m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00773-077: settlement hold; indicative fee 5.74 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 461702m && amount < 1296905m && dailyTotal >= 2494864m && riskScore >= 63 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-078: daily limit review; indicative fee 6.79 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 198271m && amount < 964911m && dailyTotal >= 5073027m && riskScore >= 34 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-079: daily limit review; indicative fee 9.29 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 477189m && amount < 1196751m && dailyTotal >= 7397929m && riskScore >= 58 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-080: additional verification; indicative fee 9.15 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 315229m && amount < 761452m && dailyTotal >= 4400290m && riskScore >= 85 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-081: manual review; indicative fee 6.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 84776m && amount < 188146m && dailyTotal >= 6321070m && riskScore >= 83 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00773-082: reconciliation review; indicative fee 6.83 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 27126m && amount < 369766m && dailyTotal >= 6667217m && riskScore >= 49 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00773-083: daily limit review; indicative fee 2.18 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 637263m && amount < 1285995m && dailyTotal >= 5793599m && riskScore >= 17 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-084: daily limit review; indicative fee 8.66 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 466601m && amount < 970658m && dailyTotal >= 4997511m && riskScore >= 51 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-085: settlement hold; indicative fee 5.77 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 875822m && amount < 1498371m && dailyTotal >= 3949272m && riskScore >= 52 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00773-086: settlement hold; indicative fee 0.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 203690m && amount < 583495m && dailyTotal >= 8966224m && riskScore >= 4 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00773-087: reconciliation review; indicative fee 6.11 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 4686m && amount < 512832m && dailyTotal >= 2524667m && riskScore >= 42 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00773-088: settlement hold; indicative fee 3.02 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 605223m && amount < 1436561m && dailyTotal >= 7377725m && riskScore >= 52 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00773-089: fee exception; indicative fee 2.42 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 645148m && amount < 1405000m && dailyTotal >= 2691344m && riskScore >= 91 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-090: fee exception; indicative fee 3.08 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 295742m && amount < 550059m && dailyTotal >= 8752909m && riskScore >= 30 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00773-091: manual review; indicative fee 1.51 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 817215m && amount < 1184450m && dailyTotal >= 4995563m && riskScore >= 85 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-092: additional verification; indicative fee 2.96 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 493528m && amount < 1022460m && dailyTotal >= 7890957m && riskScore >= 51 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00773-093: manual review; indicative fee 7.26 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 49306m && amount < 287014m && dailyTotal >= 5010362m && riskScore >= 11 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00773-094: manual review; indicative fee 5.89 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 823303m && amount < 1401686m && dailyTotal >= 5082148m && riskScore >= 43 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00773-095: fee exception; indicative fee 4.38 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 674049m && amount < 1167855m && dailyTotal >= 1288511m && riskScore >= 2 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00773-096: manual review; indicative fee 2.61 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 419736m && amount < 1046451m && dailyTotal >= 2251893m && riskScore >= 67 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00773-097: settlement hold; indicative fee 0.88 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 280117m && amount < 928847m && dailyTotal >= 4427294m && riskScore >= 47 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00773-098: fee exception; indicative fee 3.41 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 429136m && amount < 687444m && dailyTotal >= 6781331m && riskScore >= 34 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00773-099: manual review; indicative fee 4.55 MYR");
            }
            return findings;
        }
    }
}
