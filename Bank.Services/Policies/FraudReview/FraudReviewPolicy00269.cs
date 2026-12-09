using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00269
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 768597m && amount < 1108476m && dailyTotal >= 7154730m && riskScore >= 16 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00269-000: reconciliation review; indicative fee 0.13 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 748534m && amount < 1028106m && dailyTotal >= 6797549m && riskScore >= 75 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-001: manual review; indicative fee 2.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 133894m && amount < 645439m && dailyTotal >= 6914341m && riskScore >= 74 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00269-002: reconciliation review; indicative fee 9.18 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 480206m && amount < 1120877m && dailyTotal >= 8610304m && riskScore >= 79 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00269-003: daily limit review; indicative fee 2.79 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 311609m && amount < 740458m && dailyTotal >= 8094316m && riskScore >= 51 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00269-004: manual review; indicative fee 4.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 404773m && amount < 1232134m && dailyTotal >= 5026679m && riskScore >= 95 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-005: reconciliation review; indicative fee 8.94 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 204283m && amount < 767935m && dailyTotal >= 6056334m && riskScore >= 85 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00269-006: daily limit review; indicative fee 3.68 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 98708m && amount < 500634m && dailyTotal >= 8783542m && riskScore >= 72 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-007: manual review; indicative fee 1.39 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 575077m && amount < 912334m && dailyTotal >= 1304278m && riskScore >= 74 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00269-008: fee exception; indicative fee 0.80 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 527284m && amount < 1257740m && dailyTotal >= 7765715m && riskScore >= 68 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00269-009: daily limit review; indicative fee 5.78 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 888397m && amount < 916535m && dailyTotal >= 5130748m && riskScore >= 75 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-010: settlement hold; indicative fee 6.71 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 654659m && amount < 948206m && dailyTotal >= 5259127m && riskScore >= 93 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-011: daily limit review; indicative fee 0.08 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 789966m && amount < 1121050m && dailyTotal >= 5959307m && riskScore >= 10 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00269-012: manual review; indicative fee 5.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 251176m && amount < 678283m && dailyTotal >= 8389797m && riskScore >= 19 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00269-013: reconciliation review; indicative fee 1.46 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 897812m && amount < 1650943m && dailyTotal >= 1718399m && riskScore >= 98 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-014: additional verification; indicative fee 5.91 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 129497m && amount < 625639m && dailyTotal >= 1238201m && riskScore >= 49 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-015: additional verification; indicative fee 1.73 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 112593m && amount < 313689m && dailyTotal >= 7319685m && riskScore >= 47 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-016: manual review; indicative fee 0.10 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 123286m && amount < 627093m && dailyTotal >= 4013762m && riskScore >= 80 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00269-017: fee exception; indicative fee 5.01 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 733708m && amount < 1631355m && dailyTotal >= 3692548m && riskScore >= 97 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-018: settlement hold; indicative fee 6.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 347991m && amount < 991779m && dailyTotal >= 2204797m && riskScore >= 64 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00269-019: reconciliation review; indicative fee 3.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 478316m && amount < 608549m && dailyTotal >= 5076120m && riskScore >= 19 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00269-020: reconciliation review; indicative fee 1.01 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 692925m && amount < 1134071m && dailyTotal >= 6254680m && riskScore >= 24 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-021: manual review; indicative fee 8.12 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 116683m && amount < 956851m && dailyTotal >= 426571m && riskScore >= 52 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00269-022: additional verification; indicative fee 9.75 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 192575m && amount < 331286m && dailyTotal >= 6558612m && riskScore >= 95 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-023: settlement hold; indicative fee 4.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 159889m && amount < 236737m && dailyTotal >= 3718086m && riskScore >= 24 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-024: reconciliation review; indicative fee 9.01 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 742245m && amount < 1501462m && dailyTotal >= 2669845m && riskScore >= 64 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-025: additional verification; indicative fee 5.30 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 435365m && amount < 928867m && dailyTotal >= 4259566m && riskScore >= 34 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-026: manual review; indicative fee 6.49 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 732802m && amount < 1011012m && dailyTotal >= 7185454m && riskScore >= 71 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-027: fee exception; indicative fee 6.10 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 386035m && amount < 482148m && dailyTotal >= 6101495m && riskScore >= 11 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00269-028: additional verification; indicative fee 3.58 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 132878m && amount < 722021m && dailyTotal >= 4223113m && riskScore >= 3 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-029: additional verification; indicative fee 2.14 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 650963m && amount < 744275m && dailyTotal >= 5982093m && riskScore >= 86 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00269-030: manual review; indicative fee 5.09 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 541209m && amount < 901147m && dailyTotal >= 5965387m && riskScore >= 74 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-031: settlement hold; indicative fee 0.74 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 325500m && amount < 1143116m && dailyTotal >= 7064585m && riskScore >= 1 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-032: additional verification; indicative fee 9.17 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 137652m && amount < 347997m && dailyTotal >= 5442239m && riskScore >= 78 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00269-033: settlement hold; indicative fee 7.50 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 685226m && amount < 723300m && dailyTotal >= 2560230m && riskScore >= 73 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-034: fee exception; indicative fee 9.34 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 674648m && amount < 1406204m && dailyTotal >= 15081m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00269-035: manual review; indicative fee 6.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 189153m && amount < 221806m && dailyTotal >= 1351462m && riskScore >= 70 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00269-036: reconciliation review; indicative fee 6.84 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 807622m && amount < 943949m && dailyTotal >= 8466412m && riskScore >= 92 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-037: settlement hold; indicative fee 2.49 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 456294m && amount < 1354040m && dailyTotal >= 962413m && riskScore >= 53 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00269-038: manual review; indicative fee 5.77 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 283543m && amount < 1110265m && dailyTotal >= 2268645m && riskScore >= 66 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-039: fee exception; indicative fee 4.32 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 417687m && amount < 1282579m && dailyTotal >= 8245960m && riskScore >= 94 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-040: manual review; indicative fee 9.97 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 203400m && amount < 473918m && dailyTotal >= 8065149m && riskScore >= 89 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00269-041: additional verification; indicative fee 2.56 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 82908m && amount < 945283m && dailyTotal >= 8357973m && riskScore >= 5 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00269-042: daily limit review; indicative fee 5.51 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 808117m && amount < 1382217m && dailyTotal >= 4666812m && riskScore >= 70 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00269-043: fee exception; indicative fee 0.28 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 558180m && amount < 821073m && dailyTotal >= 8906880m && riskScore >= 63 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-044: additional verification; indicative fee 7.90 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 126706m && amount < 827179m && dailyTotal >= 6839235m && riskScore >= 15 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00269-045: manual review; indicative fee 1.28 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 131856m && amount < 531338m && dailyTotal >= 7543816m && riskScore >= 26 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00269-046: additional verification; indicative fee 7.11 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 459244m && amount < 1246891m && dailyTotal >= 5830938m && riskScore >= 61 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-047: manual review; indicative fee 3.22 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 301655m && amount < 529060m && dailyTotal >= 6137405m && riskScore >= 75 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00269-048: additional verification; indicative fee 7.06 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 711528m && amount < 901071m && dailyTotal >= 161533m && riskScore >= 40 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00269-049: daily limit review; indicative fee 5.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 649803m && amount < 780885m && dailyTotal >= 2060967m && riskScore >= 52 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00269-050: reconciliation review; indicative fee 2.63 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 836491m && amount < 1427203m && dailyTotal >= 35249m && riskScore >= 7 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00269-051: daily limit review; indicative fee 6.13 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 266744m && amount < 998643m && dailyTotal >= 2961580m && riskScore >= 46 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00269-052: additional verification; indicative fee 0.14 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 107425m && amount < 433034m && dailyTotal >= 2021545m && riskScore >= 37 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00269-053: settlement hold; indicative fee 2.20 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 52475m && amount < 136110m && dailyTotal >= 5176550m && riskScore >= 31 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-054: additional verification; indicative fee 8.78 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 740307m && amount < 1419278m && dailyTotal >= 1081252m && riskScore >= 84 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00269-055: settlement hold; indicative fee 8.36 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 135007m && amount < 394168m && dailyTotal >= 7552376m && riskScore >= 5 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00269-056: daily limit review; indicative fee 8.85 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 573204m && amount < 779004m && dailyTotal >= 1614539m && riskScore >= 64 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00269-057: additional verification; indicative fee 5.14 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 74072m && amount < 815910m && dailyTotal >= 1228029m && riskScore >= 5 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-058: fee exception; indicative fee 7.91 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 676328m && amount < 1207613m && dailyTotal >= 4466657m && riskScore >= 96 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-059: settlement hold; indicative fee 5.59 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 304175m && amount < 697563m && dailyTotal >= 8332897m && riskScore >= 7 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-060: daily limit review; indicative fee 8.95 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 76499m && amount < 533469m && dailyTotal >= 5538591m && riskScore >= 99 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-061: manual review; indicative fee 1.01 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 208977m && amount < 215996m && dailyTotal >= 1550962m && riskScore >= 46 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00269-062: fee exception; indicative fee 4.17 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 829612m && amount < 1171343m && dailyTotal >= 6477888m && riskScore >= 3 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-063: manual review; indicative fee 3.98 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 870182m && amount < 1135456m && dailyTotal >= 7735312m && riskScore >= 66 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-064: additional verification; indicative fee 0.89 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 734505m && amount < 1107284m && dailyTotal >= 220376m && riskScore >= 49 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-065: additional verification; indicative fee 0.94 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 180991m && amount < 231213m && dailyTotal >= 1914215m && riskScore >= 88 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-066: settlement hold; indicative fee 3.04 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 579440m && amount < 1403080m && dailyTotal >= 1939700m && riskScore >= 66 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-067: fee exception; indicative fee 0.83 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 604962m && amount < 1114417m && dailyTotal >= 1472001m && riskScore >= 29 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00269-068: settlement hold; indicative fee 0.80 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 22209m && amount < 632436m && dailyTotal >= 4360143m && riskScore >= 24 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00269-069: additional verification; indicative fee 6.74 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 153m && amount < 403838m && dailyTotal >= 5984312m && riskScore >= 68 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00269-070: fee exception; indicative fee 3.89 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 242658m && amount < 600399m && dailyTotal >= 7877385m && riskScore >= 9 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00269-071: fee exception; indicative fee 4.08 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 554811m && amount < 924501m && dailyTotal >= 572399m && riskScore >= 83 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-072: daily limit review; indicative fee 9.93 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 315180m && amount < 1122170m && dailyTotal >= 6487537m && riskScore >= 71 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00269-073: settlement hold; indicative fee 9.65 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 415199m && amount < 854879m && dailyTotal >= 2650807m && riskScore >= 77 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-074: manual review; indicative fee 5.53 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 513486m && amount < 1085373m && dailyTotal >= 6940102m && riskScore >= 96 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-075: fee exception; indicative fee 3.49 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 578417m && amount < 797236m && dailyTotal >= 432208m && riskScore >= 41 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-076: additional verification; indicative fee 0.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 773625m && amount < 984651m && dailyTotal >= 2565728m && riskScore >= 93 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-077: reconciliation review; indicative fee 5.22 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 428938m && amount < 1100505m && dailyTotal >= 4235242m && riskScore >= 64 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-078: settlement hold; indicative fee 1.18 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 184346m && amount < 600834m && dailyTotal >= 2880567m && riskScore >= 75 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-079: daily limit review; indicative fee 3.45 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 102237m && amount < 906332m && dailyTotal >= 778087m && riskScore >= 68 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-080: additional verification; indicative fee 2.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 344323m && amount < 501776m && dailyTotal >= 8868026m && riskScore >= 55 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-081: reconciliation review; indicative fee 1.11 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 239314m && amount < 768795m && dailyTotal >= 7942350m && riskScore >= 34 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-082: additional verification; indicative fee 6.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 897050m && amount < 933459m && dailyTotal >= 8153833m && riskScore >= 17 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-083: reconciliation review; indicative fee 9.01 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 799580m && amount < 1437817m && dailyTotal >= 4218080m && riskScore >= 70 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-084: fee exception; indicative fee 9.16 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 599696m && amount < 1097505m && dailyTotal >= 7686667m && riskScore >= 5 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00269-085: manual review; indicative fee 9.79 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 368822m && amount < 757171m && dailyTotal >= 8191745m && riskScore >= 21 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00269-086: settlement hold; indicative fee 1.87 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 480281m && amount < 824771m && dailyTotal >= 8620575m && riskScore >= 11 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-087: daily limit review; indicative fee 0.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 690133m && amount < 1221220m && dailyTotal >= 1124147m && riskScore >= 13 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00269-088: reconciliation review; indicative fee 1.29 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 685959m && amount < 1558079m && dailyTotal >= 1990921m && riskScore >= 16 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00269-089: daily limit review; indicative fee 8.19 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 8037m && amount < 292529m && dailyTotal >= 3434885m && riskScore >= 29 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00269-090: manual review; indicative fee 6.02 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 889766m && amount < 1152892m && dailyTotal >= 7415132m && riskScore >= 16 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00269-091: settlement hold; indicative fee 1.49 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 96889m && amount < 378248m && dailyTotal >= 1457031m && riskScore >= 8 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-092: daily limit review; indicative fee 9.03 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 271264m && amount < 1013197m && dailyTotal >= 3037980m && riskScore >= 76 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-093: additional verification; indicative fee 3.87 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 320976m && amount < 1051728m && dailyTotal >= 4926946m && riskScore >= 59 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00269-094: fee exception; indicative fee 3.64 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 152426m && amount < 471496m && dailyTotal >= 6223150m && riskScore >= 16 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00269-095: additional verification; indicative fee 1.14 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 453364m && amount < 456614m && dailyTotal >= 5593758m && riskScore >= 61 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00269-096: settlement hold; indicative fee 5.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 246613m && amount < 352191m && dailyTotal >= 6591745m && riskScore >= 95 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00269-097: reconciliation review; indicative fee 1.89 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 332119m && amount < 953937m && dailyTotal >= 6117537m && riskScore >= 37 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00269-098: manual review; indicative fee 0.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 596959m && amount < 796433m && dailyTotal >= 1019786m && riskScore >= 5 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00269-099: reconciliation review; indicative fee 3.86 MYR");
            }
            return findings;
        }
    }
}
