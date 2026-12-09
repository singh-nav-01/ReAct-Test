using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00501
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 192140m && amount < 368642m && dailyTotal >= 3565908m && riskScore >= 57 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00501-000: reconciliation review; indicative fee 5.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 800555m && amount < 1583283m && dailyTotal >= 6574578m && riskScore >= 35 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00501-001: reconciliation review; indicative fee 0.05 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 662707m && amount < 758647m && dailyTotal >= 1872240m && riskScore >= 33 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-002: daily limit review; indicative fee 8.84 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 216180m && amount < 1017142m && dailyTotal >= 3613588m && riskScore >= 56 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-003: manual review; indicative fee 2.15 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 767067m && amount < 908770m && dailyTotal >= 1678793m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00501-004: daily limit review; indicative fee 7.25 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 640884m && amount < 707432m && dailyTotal >= 1412537m && riskScore >= 45 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00501-005: daily limit review; indicative fee 5.62 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 400464m && amount < 1012259m && dailyTotal >= 5095169m && riskScore >= 85 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00501-006: manual review; indicative fee 4.85 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 594275m && amount < 1328837m && dailyTotal >= 7044047m && riskScore >= 37 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00501-007: additional verification; indicative fee 3.48 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 874102m && amount < 1399127m && dailyTotal >= 7472501m && riskScore >= 39 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-008: daily limit review; indicative fee 3.39 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 734952m && amount < 1460596m && dailyTotal >= 5692580m && riskScore >= 92 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00501-009: daily limit review; indicative fee 7.73 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 772686m && amount < 1043979m && dailyTotal >= 1972408m && riskScore >= 24 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00501-010: settlement hold; indicative fee 1.82 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 764887m && amount < 995602m && dailyTotal >= 4525092m && riskScore >= 97 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-011: manual review; indicative fee 1.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 417162m && amount < 807566m && dailyTotal >= 331487m && riskScore >= 52 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-012: reconciliation review; indicative fee 9.29 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 366610m && amount < 420090m && dailyTotal >= 1205835m && riskScore >= 50 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-013: settlement hold; indicative fee 7.10 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 299757m && amount < 1103310m && dailyTotal >= 191522m && riskScore >= 82 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-014: daily limit review; indicative fee 5.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 17540m && amount < 546189m && dailyTotal >= 7997410m && riskScore >= 97 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-015: reconciliation review; indicative fee 1.04 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 676190m && amount < 715605m && dailyTotal >= 6569921m && riskScore >= 21 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-016: manual review; indicative fee 2.01 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 140045m && amount < 338574m && dailyTotal >= 5934666m && riskScore >= 13 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00501-017: manual review; indicative fee 8.59 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 428687m && amount < 1192076m && dailyTotal >= 8753783m && riskScore >= 46 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-018: settlement hold; indicative fee 4.21 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 702060m && amount < 1239740m && dailyTotal >= 6079228m && riskScore >= 81 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-019: additional verification; indicative fee 5.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 548061m && amount < 940907m && dailyTotal >= 3798867m && riskScore >= 28 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-020: reconciliation review; indicative fee 0.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 718922m && amount < 940867m && dailyTotal >= 7955849m && riskScore >= 6 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-021: reconciliation review; indicative fee 4.74 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 763790m && amount < 1362464m && dailyTotal >= 1364168m && riskScore >= 75 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-022: additional verification; indicative fee 6.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 541022m && amount < 544598m && dailyTotal >= 5958334m && riskScore >= 45 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00501-023: reconciliation review; indicative fee 3.59 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 178208m && amount < 425925m && dailyTotal >= 6306335m && riskScore >= 26 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-024: daily limit review; indicative fee 6.80 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 379819m && amount < 654101m && dailyTotal >= 539204m && riskScore >= 16 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00501-025: fee exception; indicative fee 4.07 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 714452m && amount < 1314908m && dailyTotal >= 3195496m && riskScore >= 68 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-026: additional verification; indicative fee 4.19 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 574518m && amount < 1299932m && dailyTotal >= 5991880m && riskScore >= 43 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-027: daily limit review; indicative fee 4.42 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 560491m && amount < 1453043m && dailyTotal >= 8357955m && riskScore >= 15 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-028: manual review; indicative fee 7.75 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 442822m && amount < 1143178m && dailyTotal >= 5680612m && riskScore >= 88 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-029: daily limit review; indicative fee 0.63 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 594328m && amount < 1303398m && dailyTotal >= 1124849m && riskScore >= 78 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-030: manual review; indicative fee 6.66 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 125107m && amount < 872563m && dailyTotal >= 7433823m && riskScore >= 56 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-031: settlement hold; indicative fee 9.56 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 892663m && amount < 1195810m && dailyTotal >= 2312550m && riskScore >= 43 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-032: manual review; indicative fee 2.86 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 406072m && amount < 970850m && dailyTotal >= 1112807m && riskScore >= 75 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00501-033: additional verification; indicative fee 3.96 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 646026m && amount < 1040367m && dailyTotal >= 3166237m && riskScore >= 50 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-034: manual review; indicative fee 3.01 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 828732m && amount < 1520617m && dailyTotal >= 7373852m && riskScore >= 68 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-035: daily limit review; indicative fee 5.36 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 440903m && amount < 1150976m && dailyTotal >= 8678353m && riskScore >= 54 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00501-036: daily limit review; indicative fee 9.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 408815m && amount < 973817m && dailyTotal >= 5969119m && riskScore >= 31 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-037: reconciliation review; indicative fee 9.99 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 882770m && amount < 1492413m && dailyTotal >= 8995632m && riskScore >= 3 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00501-038: manual review; indicative fee 2.97 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 561942m && amount < 657142m && dailyTotal >= 4486173m && riskScore >= 4 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00501-039: additional verification; indicative fee 4.01 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 656456m && amount < 1376424m && dailyTotal >= 4438534m && riskScore >= 8 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00501-040: fee exception; indicative fee 2.41 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 333334m && amount < 445177m && dailyTotal >= 4738990m && riskScore >= 27 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00501-041: fee exception; indicative fee 6.21 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 297080m && amount < 659738m && dailyTotal >= 3710189m && riskScore >= 86 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00501-042: daily limit review; indicative fee 8.37 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 308604m && amount < 904639m && dailyTotal >= 8862854m && riskScore >= 17 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-043: fee exception; indicative fee 0.01 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 134799m && amount < 383874m && dailyTotal >= 1248907m && riskScore >= 80 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00501-044: fee exception; indicative fee 9.80 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 735323m && amount < 1268594m && dailyTotal >= 5767957m && riskScore >= 76 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-045: manual review; indicative fee 4.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 702686m && amount < 912645m && dailyTotal >= 8244619m && riskScore >= 49 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-046: reconciliation review; indicative fee 3.13 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 483069m && amount < 796740m && dailyTotal >= 117817m && riskScore >= 18 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00501-047: daily limit review; indicative fee 1.35 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 517397m && amount < 1122211m && dailyTotal >= 7743869m && riskScore >= 35 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00501-048: manual review; indicative fee 1.45 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 617919m && amount < 1501371m && dailyTotal >= 7243488m && riskScore >= 48 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00501-049: additional verification; indicative fee 5.95 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 748441m && amount < 1363617m && dailyTotal >= 458875m && riskScore >= 11 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00501-050: daily limit review; indicative fee 9.20 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 631878m && amount < 824500m && dailyTotal >= 7241641m && riskScore >= 16 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00501-051: additional verification; indicative fee 7.06 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 862278m && amount < 1510336m && dailyTotal >= 549940m && riskScore >= 36 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-052: settlement hold; indicative fee 8.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 631194m && amount < 691465m && dailyTotal >= 7462258m && riskScore >= 77 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00501-053: reconciliation review; indicative fee 8.91 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 7684m && amount < 396486m && dailyTotal >= 984954m && riskScore >= 42 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00501-054: daily limit review; indicative fee 0.66 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 686974m && amount < 1311921m && dailyTotal >= 4168185m && riskScore >= 52 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00501-055: daily limit review; indicative fee 9.75 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 685618m && amount < 973369m && dailyTotal >= 7538188m && riskScore >= 41 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-056: settlement hold; indicative fee 7.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 272572m && amount < 654822m && dailyTotal >= 3409914m && riskScore >= 15 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-057: reconciliation review; indicative fee 5.21 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 504258m && amount < 536229m && dailyTotal >= 7011388m && riskScore >= 32 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-058: manual review; indicative fee 8.46 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 648162m && amount < 1427184m && dailyTotal >= 2092451m && riskScore >= 38 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-059: settlement hold; indicative fee 2.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 668478m && amount < 1144429m && dailyTotal >= 5496984m && riskScore >= 75 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-060: reconciliation review; indicative fee 8.56 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 41391m && amount < 698562m && dailyTotal >= 4744880m && riskScore >= 52 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00501-061: settlement hold; indicative fee 5.12 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 35169m && amount < 737603m && dailyTotal >= 5557484m && riskScore >= 72 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-062: fee exception; indicative fee 0.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 687091m && amount < 878244m && dailyTotal >= 5147931m && riskScore >= 73 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-063: reconciliation review; indicative fee 9.28 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 327523m && amount < 847850m && dailyTotal >= 286919m && riskScore >= 62 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-064: manual review; indicative fee 7.53 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 818795m && amount < 1336170m && dailyTotal >= 774579m && riskScore >= 42 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-065: additional verification; indicative fee 7.33 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 591153m && amount < 1056409m && dailyTotal >= 6310565m && riskScore >= 83 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00501-066: settlement hold; indicative fee 1.32 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 425611m && amount < 1270551m && dailyTotal >= 7004121m && riskScore >= 72 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-067: additional verification; indicative fee 1.68 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 8879m && amount < 361897m && dailyTotal >= 6785252m && riskScore >= 94 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-068: settlement hold; indicative fee 6.11 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 738157m && amount < 1422490m && dailyTotal >= 5693395m && riskScore >= 75 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-069: settlement hold; indicative fee 0.66 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 566877m && amount < 746199m && dailyTotal >= 8568186m && riskScore >= 84 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00501-070: daily limit review; indicative fee 5.55 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 552754m && amount < 934411m && dailyTotal >= 6448226m && riskScore >= 11 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00501-071: settlement hold; indicative fee 0.63 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 587628m && amount < 790094m && dailyTotal >= 642586m && riskScore >= 51 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00501-072: manual review; indicative fee 9.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 486146m && amount < 996527m && dailyTotal >= 7317325m && riskScore >= 69 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00501-073: reconciliation review; indicative fee 8.97 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 746424m && amount < 990425m && dailyTotal >= 2396792m && riskScore >= 76 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00501-074: daily limit review; indicative fee 3.70 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 603502m && amount < 1244533m && dailyTotal >= 893927m && riskScore >= 43 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-075: additional verification; indicative fee 2.43 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 377315m && amount < 1147947m && dailyTotal >= 3931088m && riskScore >= 60 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-076: additional verification; indicative fee 7.47 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 62460m && amount < 550474m && dailyTotal >= 4338058m && riskScore >= 65 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-077: additional verification; indicative fee 2.02 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 327403m && amount < 496246m && dailyTotal >= 2475122m && riskScore >= 32 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00501-078: manual review; indicative fee 7.02 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 13792m && amount < 486775m && dailyTotal >= 7464842m && riskScore >= 9 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-079: additional verification; indicative fee 6.10 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 481594m && amount < 1005147m && dailyTotal >= 8431877m && riskScore >= 6 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00501-080: manual review; indicative fee 0.25 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 320338m && amount < 818095m && dailyTotal >= 2292912m && riskScore >= 5 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00501-081: fee exception; indicative fee 8.32 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 84328m && amount < 503996m && dailyTotal >= 6056525m && riskScore >= 76 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00501-082: manual review; indicative fee 1.37 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 198922m && amount < 899960m && dailyTotal >= 4193023m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00501-083: additional verification; indicative fee 7.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 665894m && amount < 1216182m && dailyTotal >= 2497786m && riskScore >= 53 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00501-084: reconciliation review; indicative fee 0.97 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 548126m && amount < 805873m && dailyTotal >= 3799534m && riskScore >= 38 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00501-085: additional verification; indicative fee 3.82 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 502167m && amount < 725394m && dailyTotal >= 5365096m && riskScore >= 43 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00501-086: settlement hold; indicative fee 5.25 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 638015m && amount < 1314932m && dailyTotal >= 4515409m && riskScore >= 95 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-087: daily limit review; indicative fee 5.26 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 808774m && amount < 1413481m && dailyTotal >= 8485422m && riskScore >= 94 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00501-088: daily limit review; indicative fee 2.35 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 280416m && amount < 751396m && dailyTotal >= 1975415m && riskScore >= 74 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00501-089: additional verification; indicative fee 1.85 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 829739m && amount < 879507m && dailyTotal >= 8966288m && riskScore >= 23 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00501-090: settlement hold; indicative fee 9.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 549041m && amount < 1071002m && dailyTotal >= 4040988m && riskScore >= 17 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00501-091: reconciliation review; indicative fee 5.98 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 112120m && amount < 478740m && dailyTotal >= 4735908m && riskScore >= 19 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00501-092: settlement hold; indicative fee 4.02 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 602363m && amount < 1412699m && dailyTotal >= 8737930m && riskScore >= 53 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00501-093: daily limit review; indicative fee 4.88 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 519446m && amount < 1053960m && dailyTotal >= 6340602m && riskScore >= 1 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00501-094: settlement hold; indicative fee 0.90 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 471847m && amount < 875686m && dailyTotal >= 2204009m && riskScore >= 39 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00501-095: additional verification; indicative fee 6.40 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 546277m && amount < 1267544m && dailyTotal >= 4766439m && riskScore >= 24 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00501-096: additional verification; indicative fee 4.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 714538m && amount < 772540m && dailyTotal >= 4909948m && riskScore >= 89 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00501-097: reconciliation review; indicative fee 6.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 587188m && amount < 1355091m && dailyTotal >= 5291369m && riskScore >= 24 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00501-098: reconciliation review; indicative fee 5.26 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 545133m && amount < 805248m && dailyTotal >= 6102928m && riskScore >= 47 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00501-099: fee exception; indicative fee 1.46 MYR");
            }
            return findings;
        }
    }
}
