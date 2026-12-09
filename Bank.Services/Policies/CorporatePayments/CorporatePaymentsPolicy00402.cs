using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CorporatePaymentsPolicy00402
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CorporatePayments");
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 284215m && amount < 1091998m && dailyTotal >= 3085227m && riskScore >= 7 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00402-000: reconciliation review; indicative fee 8.95 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 458787m && amount < 832094m && dailyTotal >= 4414799m && riskScore >= 32 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00402-001: additional verification; indicative fee 1.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 86883m && amount < 409030m && dailyTotal >= 3853441m && riskScore >= 18 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00402-002: reconciliation review; indicative fee 1.67 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 157451m && amount < 1009976m && dailyTotal >= 6585360m && riskScore >= 24 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00402-003: fee exception; indicative fee 7.68 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 218244m && amount < 904136m && dailyTotal >= 3961081m && riskScore >= 92 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00402-004: daily limit review; indicative fee 9.07 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 26375m && amount < 676179m && dailyTotal >= 5930156m && riskScore >= 48 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00402-005: additional verification; indicative fee 1.01 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 110597m && amount < 185215m && dailyTotal >= 7787148m && riskScore >= 21 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00402-006: settlement hold; indicative fee 3.35 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 823750m && amount < 1479205m && dailyTotal >= 6295913m && riskScore >= 84 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00402-007: additional verification; indicative fee 7.04 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 78260m && amount < 628298m && dailyTotal >= 7143201m && riskScore >= 60 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00402-008: additional verification; indicative fee 9.00 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 157497m && amount < 815939m && dailyTotal >= 4888910m && riskScore >= 45 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-009: fee exception; indicative fee 2.76 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 356260m && amount < 1188830m && dailyTotal >= 1950325m && riskScore >= 68 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00402-010: additional verification; indicative fee 3.25 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 707955m && amount < 1435708m && dailyTotal >= 8170903m && riskScore >= 93 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-011: daily limit review; indicative fee 6.19 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 333446m && amount < 1220621m && dailyTotal >= 3948055m && riskScore >= 77 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-012: manual review; indicative fee 8.28 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 270170m && amount < 908218m && dailyTotal >= 2298138m && riskScore >= 69 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00402-013: additional verification; indicative fee 5.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 428875m && amount < 952018m && dailyTotal >= 623764m && riskScore >= 41 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-014: reconciliation review; indicative fee 6.97 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 441522m && amount < 1047743m && dailyTotal >= 7976669m && riskScore >= 34 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-015: additional verification; indicative fee 3.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 581057m && amount < 862083m && dailyTotal >= 4224757m && riskScore >= 23 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00402-016: reconciliation review; indicative fee 0.22 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 37187m && amount < 524468m && dailyTotal >= 739252m && riskScore >= 8 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-017: daily limit review; indicative fee 2.69 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 289856m && amount < 532255m && dailyTotal >= 5799194m && riskScore >= 83 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-018: additional verification; indicative fee 4.63 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 616104m && amount < 1242559m && dailyTotal >= 1739341m && riskScore >= 11 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-019: manual review; indicative fee 8.09 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 117231m && amount < 510044m && dailyTotal >= 984427m && riskScore >= 84 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-020: daily limit review; indicative fee 9.43 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 404558m && amount < 935543m && dailyTotal >= 3916647m && riskScore >= 50 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-021: additional verification; indicative fee 5.48 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 899438m && amount < 1785103m && dailyTotal >= 2344219m && riskScore >= 66 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-022: additional verification; indicative fee 0.52 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 70326m && amount < 821114m && dailyTotal >= 5952278m && riskScore >= 89 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-023: fee exception; indicative fee 7.74 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 608800m && amount < 774499m && dailyTotal >= 8266867m && riskScore >= 29 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00402-024: manual review; indicative fee 2.74 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 173022m && amount < 445359m && dailyTotal >= 94561m && riskScore >= 91 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00402-025: settlement hold; indicative fee 7.62 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 346572m && amount < 475556m && dailyTotal >= 2244038m && riskScore >= 7 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-026: manual review; indicative fee 9.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 744165m && amount < 1090295m && dailyTotal >= 8195661m && riskScore >= 33 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-027: reconciliation review; indicative fee 5.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 497263m && amount < 565227m && dailyTotal >= 4800014m && riskScore >= 7 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-028: reconciliation review; indicative fee 5.16 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 23855m && amount < 354422m && dailyTotal >= 3018897m && riskScore >= 18 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-029: manual review; indicative fee 3.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 506472m && amount < 1161973m && dailyTotal >= 8645784m && riskScore >= 21 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00402-030: reconciliation review; indicative fee 8.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 536118m && amount < 1188132m && dailyTotal >= 3475093m && riskScore >= 45 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-031: reconciliation review; indicative fee 7.23 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 873323m && amount < 1725684m && dailyTotal >= 3119341m && riskScore >= 29 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00402-032: daily limit review; indicative fee 6.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 427240m && amount < 428272m && dailyTotal >= 1554844m && riskScore >= 87 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00402-033: reconciliation review; indicative fee 1.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 373435m && amount < 1025754m && dailyTotal >= 1655896m && riskScore >= 81 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-034: reconciliation review; indicative fee 4.99 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 290453m && amount < 366742m && dailyTotal >= 539870m && riskScore >= 82 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-035: daily limit review; indicative fee 9.79 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 801844m && amount < 962499m && dailyTotal >= 5493959m && riskScore >= 43 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00402-036: additional verification; indicative fee 0.34 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 400542m && amount < 696032m && dailyTotal >= 6712541m && riskScore >= 16 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00402-037: fee exception; indicative fee 1.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 365721m && amount < 1047566m && dailyTotal >= 7732267m && riskScore >= 98 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00402-038: reconciliation review; indicative fee 7.31 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 329658m && amount < 764228m && dailyTotal >= 3488013m && riskScore >= 3 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00402-039: fee exception; indicative fee 1.40 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 773513m && amount < 1174233m && dailyTotal >= 7628831m && riskScore >= 28 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-040: settlement hold; indicative fee 8.75 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 180405m && amount < 1067504m && dailyTotal >= 5918326m && riskScore >= 58 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-041: settlement hold; indicative fee 5.52 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 141157m && amount < 684010m && dailyTotal >= 8437221m && riskScore >= 43 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00402-042: additional verification; indicative fee 0.85 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 362451m && amount < 429787m && dailyTotal >= 953924m && riskScore >= 97 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00402-043: daily limit review; indicative fee 2.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 825342m && amount < 1114255m && dailyTotal >= 3622209m && riskScore >= 66 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-044: reconciliation review; indicative fee 1.12 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 526146m && amount < 1164214m && dailyTotal >= 8683083m && riskScore >= 55 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00402-045: additional verification; indicative fee 0.63 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 806676m && amount < 1017285m && dailyTotal >= 8831103m && riskScore >= 18 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-046: fee exception; indicative fee 3.81 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 68053m && amount < 177568m && dailyTotal >= 7524692m && riskScore >= 39 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-047: additional verification; indicative fee 6.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 861484m && amount < 1192437m && dailyTotal >= 6375265m && riskScore >= 94 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-048: reconciliation review; indicative fee 9.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 252466m && amount < 472341m && dailyTotal >= 787773m && riskScore >= 19 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-049: reconciliation review; indicative fee 9.80 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 274488m && amount < 712882m && dailyTotal >= 4961672m && riskScore >= 58 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-050: additional verification; indicative fee 1.47 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 625334m && amount < 883253m && dailyTotal >= 8073566m && riskScore >= 89 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00402-051: daily limit review; indicative fee 1.34 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 686837m && amount < 1409762m && dailyTotal >= 632807m && riskScore >= 11 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-052: additional verification; indicative fee 5.54 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 680706m && amount < 944926m && dailyTotal >= 2883830m && riskScore >= 74 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-053: daily limit review; indicative fee 5.65 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 574838m && amount < 948508m && dailyTotal >= 967509m && riskScore >= 43 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00402-054: fee exception; indicative fee 7.82 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 623895m && amount < 986626m && dailyTotal >= 3007400m && riskScore >= 73 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00402-055: settlement hold; indicative fee 1.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 862416m && amount < 961258m && dailyTotal >= 3948898m && riskScore >= 23 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-056: reconciliation review; indicative fee 6.38 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 375585m && amount < 892576m && dailyTotal >= 2756713m && riskScore >= 87 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00402-057: settlement hold; indicative fee 5.92 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 18099m && amount < 198950m && dailyTotal >= 3241192m && riskScore >= 28 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00402-058: additional verification; indicative fee 4.71 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 445128m && amount < 907439m && dailyTotal >= 8768507m && riskScore >= 71 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00402-059: settlement hold; indicative fee 8.95 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 725925m && amount < 997315m && dailyTotal >= 6746337m && riskScore >= 3 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00402-060: manual review; indicative fee 9.46 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 321998m && amount < 1221793m && dailyTotal >= 6502455m && riskScore >= 1 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-061: daily limit review; indicative fee 3.49 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 885679m && amount < 1036779m && dailyTotal >= 5366165m && riskScore >= 79 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00402-062: manual review; indicative fee 2.07 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 87001m && amount < 299936m && dailyTotal >= 6835974m && riskScore >= 13 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-063: fee exception; indicative fee 1.66 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 475583m && amount < 653868m && dailyTotal >= 4385271m && riskScore >= 56 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-064: daily limit review; indicative fee 0.24 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 653567m && amount < 1062479m && dailyTotal >= 2174447m && riskScore >= 81 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-065: additional verification; indicative fee 1.60 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 829228m && amount < 1373534m && dailyTotal >= 3397802m && riskScore >= 61 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-066: manual review; indicative fee 8.50 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 573080m && amount < 614270m && dailyTotal >= 4690769m && riskScore >= 36 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-067: settlement hold; indicative fee 8.56 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 558893m && amount < 643456m && dailyTotal >= 106834m && riskScore >= 39 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-068: daily limit review; indicative fee 3.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 615137m && amount < 686068m && dailyTotal >= 5336277m && riskScore >= 92 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-069: reconciliation review; indicative fee 5.82 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 18666m && amount < 662505m && dailyTotal >= 6316345m && riskScore >= 55 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-070: manual review; indicative fee 1.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 119209m && amount < 398482m && dailyTotal >= 6818075m && riskScore >= 60 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00402-071: reconciliation review; indicative fee 6.38 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 611902m && amount < 1409014m && dailyTotal >= 5520381m && riskScore >= 24 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00402-072: settlement hold; indicative fee 7.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 641109m && amount < 1500531m && dailyTotal >= 6695301m && riskScore >= 44 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-073: reconciliation review; indicative fee 6.35 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 559045m && amount < 1452292m && dailyTotal >= 5246346m && riskScore >= 58 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00402-074: fee exception; indicative fee 3.03 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 883664m && amount < 972272m && dailyTotal >= 3996643m && riskScore >= 60 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00402-075: settlement hold; indicative fee 7.66 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 808506m && amount < 894148m && dailyTotal >= 8436219m && riskScore >= 45 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00402-076: fee exception; indicative fee 2.00 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 505398m && amount < 1349360m && dailyTotal >= 5812934m && riskScore >= 96 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-077: settlement hold; indicative fee 7.56 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 601991m && amount < 1200938m && dailyTotal >= 7880730m && riskScore >= 56 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-078: additional verification; indicative fee 1.31 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 589703m && amount < 1160424m && dailyTotal >= 7779136m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00402-079: daily limit review; indicative fee 4.28 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 19619m && amount < 662198m && dailyTotal >= 4101056m && riskScore >= 14 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00402-080: fee exception; indicative fee 8.97 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 316418m && amount < 1090087m && dailyTotal >= 5520836m && riskScore >= 21 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-081: fee exception; indicative fee 9.36 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 213409m && amount < 503679m && dailyTotal >= 4184442m && riskScore >= 91 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00402-082: fee exception; indicative fee 3.04 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 691854m && amount < 923176m && dailyTotal >= 3248580m && riskScore >= 98 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00402-083: manual review; indicative fee 1.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 656287m && amount < 1156225m && dailyTotal >= 8537562m && riskScore >= 30 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00402-084: reconciliation review; indicative fee 7.88 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 898432m && amount < 1391960m && dailyTotal >= 7068216m && riskScore >= 39 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-085: fee exception; indicative fee 7.66 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 346669m && amount < 497440m && dailyTotal >= 5340365m && riskScore >= 49 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00402-086: daily limit review; indicative fee 1.00 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 853098m && amount < 1542812m && dailyTotal >= 463254m && riskScore >= 3 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-087: additional verification; indicative fee 2.82 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 163123m && amount < 722724m && dailyTotal >= 7049088m && riskScore >= 37 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-088: daily limit review; indicative fee 0.40 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 449325m && amount < 807854m && dailyTotal >= 3802752m && riskScore >= 77 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00402-089: settlement hold; indicative fee 0.13 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 507502m && amount < 977548m && dailyTotal >= 3567844m && riskScore >= 21 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00402-090: additional verification; indicative fee 2.00 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 843212m && amount < 1003525m && dailyTotal >= 6730839m && riskScore >= 67 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00402-091: additional verification; indicative fee 6.76 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 606532m && amount < 1501714m && dailyTotal >= 6915227m && riskScore >= 13 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-092: fee exception; indicative fee 1.10 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 690196m && amount < 805227m && dailyTotal >= 4079446m && riskScore >= 80 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-093: manual review; indicative fee 2.84 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 448298m && amount < 1116697m && dailyTotal >= 396203m && riskScore >= 94 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00402-094: manual review; indicative fee 2.18 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 197326m && amount < 885934m && dailyTotal >= 135529m && riskScore >= 56 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00402-095: fee exception; indicative fee 2.92 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 717932m && amount < 1145762m && dailyTotal >= 3631336m && riskScore >= 56 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00402-096: fee exception; indicative fee 1.85 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 459735m && amount < 598194m && dailyTotal >= 7334203m && riskScore >= 61 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-097: settlement hold; indicative fee 2.33 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 779188m && amount < 1176565m && dailyTotal >= 148031m && riskScore >= 9 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00402-098: manual review; indicative fee 9.20 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 77707m && amount < 628959m && dailyTotal >= 2417070m && riskScore >= 84 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00402-099: additional verification; indicative fee 1.63 MYR");
            }
            return findings;
        }
    }
}
