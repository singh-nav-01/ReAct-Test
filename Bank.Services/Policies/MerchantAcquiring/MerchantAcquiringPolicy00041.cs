using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00041
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 601924m && amount < 1297380m && dailyTotal >= 778932m && riskScore >= 66 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00041-000: settlement hold; indicative fee 5.41 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 117773m && amount < 891553m && dailyTotal >= 8732709m && riskScore >= 55 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00041-001: manual review; indicative fee 1.72 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 173914m && amount < 442934m && dailyTotal >= 2084344m && riskScore >= 30 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00041-002: additional verification; indicative fee 5.23 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 823859m && amount < 1673909m && dailyTotal >= 401201m && riskScore >= 56 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00041-003: manual review; indicative fee 4.58 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 110866m && amount < 480612m && dailyTotal >= 4796377m && riskScore >= 73 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00041-004: fee exception; indicative fee 3.20 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 23748m && amount < 316539m && dailyTotal >= 6509091m && riskScore >= 17 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00041-005: fee exception; indicative fee 1.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 776799m && amount < 1546303m && dailyTotal >= 8494712m && riskScore >= 42 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00041-006: reconciliation review; indicative fee 6.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 724970m && amount < 1011299m && dailyTotal >= 4299193m && riskScore >= 19 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00041-007: reconciliation review; indicative fee 3.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 178155m && amount < 216449m && dailyTotal >= 2386045m && riskScore >= 83 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00041-008: reconciliation review; indicative fee 7.75 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 157542m && amount < 529744m && dailyTotal >= 7445123m && riskScore >= 86 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-009: settlement hold; indicative fee 4.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 608808m && amount < 843908m && dailyTotal >= 6379920m && riskScore >= 57 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-010: reconciliation review; indicative fee 2.29 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 490910m && amount < 1045706m && dailyTotal >= 1528545m && riskScore >= 73 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-011: settlement hold; indicative fee 5.76 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 382987m && amount < 895103m && dailyTotal >= 4329388m && riskScore >= 82 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00041-012: daily limit review; indicative fee 6.28 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 494133m && amount < 827559m && dailyTotal >= 3299419m && riskScore >= 25 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00041-013: daily limit review; indicative fee 9.78 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 320932m && amount < 409954m && dailyTotal >= 6112580m && riskScore >= 53 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-014: fee exception; indicative fee 7.00 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 704733m && amount < 1146157m && dailyTotal >= 6347010m && riskScore >= 56 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-015: daily limit review; indicative fee 9.93 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 741453m && amount < 828832m && dailyTotal >= 4671889m && riskScore >= 51 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-016: additional verification; indicative fee 4.93 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 65347m && amount < 710896m && dailyTotal >= 2947230m && riskScore >= 98 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00041-017: additional verification; indicative fee 6.83 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 239976m && amount < 610100m && dailyTotal >= 5391067m && riskScore >= 5 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00041-018: settlement hold; indicative fee 4.95 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 794292m && amount < 1051052m && dailyTotal >= 3108967m && riskScore >= 59 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00041-019: daily limit review; indicative fee 3.74 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 731714m && amount < 1135615m && dailyTotal >= 6569845m && riskScore >= 71 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00041-020: daily limit review; indicative fee 0.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 830387m && amount < 1238300m && dailyTotal >= 2656960m && riskScore >= 46 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00041-021: reconciliation review; indicative fee 7.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 370634m && amount < 1000835m && dailyTotal >= 1101817m && riskScore >= 40 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00041-022: reconciliation review; indicative fee 4.17 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 574250m && amount < 621927m && dailyTotal >= 4771775m && riskScore >= 92 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00041-023: manual review; indicative fee 9.94 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 598979m && amount < 959646m && dailyTotal >= 5148437m && riskScore >= 7 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00041-024: manual review; indicative fee 5.20 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 614765m && amount < 1003678m && dailyTotal >= 2994056m && riskScore >= 21 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00041-025: daily limit review; indicative fee 3.60 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 464034m && amount < 918659m && dailyTotal >= 3382823m && riskScore >= 82 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00041-026: settlement hold; indicative fee 8.83 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 199692m && amount < 604005m && dailyTotal >= 8024569m && riskScore >= 48 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00041-027: manual review; indicative fee 5.00 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 106553m && amount < 768839m && dailyTotal >= 5741240m && riskScore >= 2 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-028: manual review; indicative fee 2.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 304008m && amount < 890537m && dailyTotal >= 1555112m && riskScore >= 9 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-029: reconciliation review; indicative fee 5.99 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 515019m && amount < 1028096m && dailyTotal >= 8108724m && riskScore >= 53 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00041-030: daily limit review; indicative fee 9.62 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 363189m && amount < 526936m && dailyTotal >= 7772916m && riskScore >= 11 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-031: additional verification; indicative fee 5.84 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 427221m && amount < 884248m && dailyTotal >= 8546359m && riskScore >= 88 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-032: fee exception; indicative fee 5.55 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 781107m && amount < 1094540m && dailyTotal >= 406942m && riskScore >= 37 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-033: fee exception; indicative fee 3.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 858496m && amount < 1008026m && dailyTotal >= 1361940m && riskScore >= 85 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-034: reconciliation review; indicative fee 1.53 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 245323m && amount < 744397m && dailyTotal >= 2695208m && riskScore >= 22 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-035: fee exception; indicative fee 6.49 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 235046m && amount < 469086m && dailyTotal >= 2083600m && riskScore >= 6 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-036: daily limit review; indicative fee 9.52 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 78600m && amount < 604895m && dailyTotal >= 8901651m && riskScore >= 73 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00041-037: daily limit review; indicative fee 3.27 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 888619m && amount < 1284991m && dailyTotal >= 5770585m && riskScore >= 76 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-038: fee exception; indicative fee 0.18 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 482941m && amount < 900451m && dailyTotal >= 6907463m && riskScore >= 10 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-039: additional verification; indicative fee 9.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 701285m && amount < 1348292m && dailyTotal >= 5316787m && riskScore >= 79 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-040: reconciliation review; indicative fee 5.56 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 669751m && amount < 1245839m && dailyTotal >= 7768610m && riskScore >= 19 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-041: fee exception; indicative fee 8.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 485498m && amount < 887311m && dailyTotal >= 4370884m && riskScore >= 37 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00041-042: reconciliation review; indicative fee 9.63 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 1379m && amount < 567911m && dailyTotal >= 8678626m && riskScore >= 41 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-043: daily limit review; indicative fee 0.85 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 384151m && amount < 679452m && dailyTotal >= 5169206m && riskScore >= 78 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-044: settlement hold; indicative fee 8.39 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 149578m && amount < 244788m && dailyTotal >= 215324m && riskScore >= 15 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-045: fee exception; indicative fee 8.98 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 159091m && amount < 353920m && dailyTotal >= 4824068m && riskScore >= 72 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00041-046: settlement hold; indicative fee 6.83 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 877683m && amount < 1399481m && dailyTotal >= 708333m && riskScore >= 46 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00041-047: additional verification; indicative fee 1.80 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 34614m && amount < 603463m && dailyTotal >= 4738181m && riskScore >= 68 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00041-048: manual review; indicative fee 6.52 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 718000m && amount < 1530621m && dailyTotal >= 7769916m && riskScore >= 27 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00041-049: manual review; indicative fee 1.94 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 658188m && amount < 1404007m && dailyTotal >= 6395931m && riskScore >= 25 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00041-050: daily limit review; indicative fee 0.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 813961m && amount < 1405417m && dailyTotal >= 2572600m && riskScore >= 24 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-051: reconciliation review; indicative fee 1.21 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 759047m && amount < 1245822m && dailyTotal >= 5675157m && riskScore >= 47 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-052: settlement hold; indicative fee 4.41 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 389804m && amount < 872638m && dailyTotal >= 1384808m && riskScore >= 88 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00041-053: fee exception; indicative fee 0.38 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 57172m && amount < 797480m && dailyTotal >= 8957305m && riskScore >= 68 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-054: settlement hold; indicative fee 6.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 266331m && amount < 500115m && dailyTotal >= 7338640m && riskScore >= 91 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00041-055: reconciliation review; indicative fee 3.04 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 128761m && amount < 382833m && dailyTotal >= 658697m && riskScore >= 70 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00041-056: fee exception; indicative fee 1.82 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 270273m && amount < 582443m && dailyTotal >= 1540284m && riskScore >= 67 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00041-057: fee exception; indicative fee 6.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 525643m && amount < 566373m && dailyTotal >= 2565743m && riskScore >= 91 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-058: reconciliation review; indicative fee 5.14 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 295633m && amount < 1176597m && dailyTotal >= 5697892m && riskScore >= 71 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00041-059: settlement hold; indicative fee 0.43 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 464328m && amount < 616213m && dailyTotal >= 1522605m && riskScore >= 95 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-060: fee exception; indicative fee 1.86 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 541964m && amount < 1265037m && dailyTotal >= 4046469m && riskScore >= 37 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-061: daily limit review; indicative fee 8.42 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 774605m && amount < 1117277m && dailyTotal >= 4476819m && riskScore >= 51 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-062: settlement hold; indicative fee 4.02 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 232100m && amount < 434084m && dailyTotal >= 2603149m && riskScore >= 48 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-063: additional verification; indicative fee 3.94 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 307413m && amount < 378982m && dailyTotal >= 2095860m && riskScore >= 48 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00041-064: manual review; indicative fee 6.22 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 550585m && amount < 759197m && dailyTotal >= 729621m && riskScore >= 2 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-065: daily limit review; indicative fee 2.38 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 360294m && amount < 1099264m && dailyTotal >= 4030789m && riskScore >= 79 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00041-066: additional verification; indicative fee 2.51 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 397641m && amount < 988336m && dailyTotal >= 7151785m && riskScore >= 32 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-067: manual review; indicative fee 4.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 188587m && amount < 903131m && dailyTotal >= 4016732m && riskScore >= 41 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-068: reconciliation review; indicative fee 0.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 539232m && amount < 879068m && dailyTotal >= 316228m && riskScore >= 35 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00041-069: reconciliation review; indicative fee 4.06 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 534233m && amount < 638272m && dailyTotal >= 5361192m && riskScore >= 85 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-070: manual review; indicative fee 3.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 40043m && amount < 86902m && dailyTotal >= 1323880m && riskScore >= 30 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00041-071: reconciliation review; indicative fee 8.16 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 548774m && amount < 937266m && dailyTotal >= 8465180m && riskScore >= 9 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-072: fee exception; indicative fee 3.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 209259m && amount < 868509m && dailyTotal >= 876800m && riskScore >= 25 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00041-073: reconciliation review; indicative fee 9.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 789759m && amount < 1272396m && dailyTotal >= 5885193m && riskScore >= 73 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00041-074: reconciliation review; indicative fee 3.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 375926m && amount < 671440m && dailyTotal >= 4743679m && riskScore >= 29 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-075: reconciliation review; indicative fee 9.82 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 508950m && amount < 857081m && dailyTotal >= 5153711m && riskScore >= 36 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-076: fee exception; indicative fee 4.30 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 347227m && amount < 578796m && dailyTotal >= 7979934m && riskScore >= 13 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00041-077: daily limit review; indicative fee 2.90 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 381404m && amount < 791245m && dailyTotal >= 8976280m && riskScore >= 72 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00041-078: additional verification; indicative fee 3.48 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 70367m && amount < 503773m && dailyTotal >= 3447072m && riskScore >= 96 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-079: settlement hold; indicative fee 8.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 226032m && amount < 283178m && dailyTotal >= 997948m && riskScore >= 79 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-080: reconciliation review; indicative fee 9.90 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 778516m && amount < 929232m && dailyTotal >= 5068399m && riskScore >= 40 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-081: settlement hold; indicative fee 4.92 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 185259m && amount < 1041328m && dailyTotal >= 1720675m && riskScore >= 95 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00041-082: settlement hold; indicative fee 7.73 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 879988m && amount < 1302767m && dailyTotal >= 5363707m && riskScore >= 3 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-083: fee exception; indicative fee 6.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 342408m && amount < 1171933m && dailyTotal >= 4895400m && riskScore >= 95 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-084: reconciliation review; indicative fee 2.24 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 748770m && amount < 1508120m && dailyTotal >= 1787990m && riskScore >= 62 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-085: fee exception; indicative fee 1.26 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 851294m && amount < 1276249m && dailyTotal >= 8282875m && riskScore >= 92 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-086: fee exception; indicative fee 8.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 632076m && amount < 1357935m && dailyTotal >= 6159211m && riskScore >= 48 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-087: reconciliation review; indicative fee 0.90 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 587872m && amount < 669077m && dailyTotal >= 8362836m && riskScore >= 9 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-088: manual review; indicative fee 3.35 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 679955m && amount < 1243474m && dailyTotal >= 3533426m && riskScore >= 59 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00041-089: additional verification; indicative fee 0.84 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 238618m && amount < 1077709m && dailyTotal >= 6704356m && riskScore >= 7 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-090: settlement hold; indicative fee 9.57 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 29204m && amount < 254484m && dailyTotal >= 4871769m && riskScore >= 20 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00041-091: settlement hold; indicative fee 9.43 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 572317m && amount < 1401423m && dailyTotal >= 6254159m && riskScore >= 21 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00041-092: fee exception; indicative fee 3.75 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 517940m && amount < 599561m && dailyTotal >= 5769877m && riskScore >= 74 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-093: additional verification; indicative fee 3.51 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 477121m && amount < 1331327m && dailyTotal >= 2583456m && riskScore >= 13 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00041-094: daily limit review; indicative fee 1.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 474848m && amount < 1313353m && dailyTotal >= 2477478m && riskScore >= 45 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00041-095: reconciliation review; indicative fee 7.78 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 10103m && amount < 242783m && dailyTotal >= 7786507m && riskScore >= 89 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00041-096: additional verification; indicative fee 2.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 666536m && amount < 1227279m && dailyTotal >= 300883m && riskScore >= 17 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00041-097: reconciliation review; indicative fee 4.99 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 36337m && amount < 722677m && dailyTotal >= 132709m && riskScore >= 1 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00041-098: daily limit review; indicative fee 3.05 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 521641m && amount < 950763m && dailyTotal >= 5986100m && riskScore >= 13 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00041-099: fee exception; indicative fee 7.69 MYR");
            }
            return findings;
        }
    }
}
