using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00777
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 595388m && amount < 1162264m && dailyTotal >= 4338020m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00777-000: daily limit review; indicative fee 3.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 426448m && amount < 778193m && dailyTotal >= 1774835m && riskScore >= 70 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00777-001: reconciliation review; indicative fee 2.58 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 252783m && amount < 797698m && dailyTotal >= 5704547m && riskScore >= 60 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00777-002: settlement hold; indicative fee 8.97 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 868367m && amount < 1260941m && dailyTotal >= 4549623m && riskScore >= 79 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-003: fee exception; indicative fee 0.22 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 705596m && amount < 1533987m && dailyTotal >= 4818461m && riskScore >= 20 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00777-004: daily limit review; indicative fee 7.99 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 80756m && amount < 616489m && dailyTotal >= 5536248m && riskScore >= 82 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-005: additional verification; indicative fee 4.86 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 442454m && amount < 1274547m && dailyTotal >= 408954m && riskScore >= 14 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-006: additional verification; indicative fee 6.86 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 435092m && amount < 484162m && dailyTotal >= 5882059m && riskScore >= 55 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-007: fee exception; indicative fee 6.11 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 493271m && amount < 720068m && dailyTotal >= 3183799m && riskScore >= 6 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-008: settlement hold; indicative fee 5.68 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 665115m && amount < 1484828m && dailyTotal >= 477202m && riskScore >= 50 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-009: settlement hold; indicative fee 8.97 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 507032m && amount < 1128539m && dailyTotal >= 5662146m && riskScore >= 69 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00777-010: manual review; indicative fee 4.69 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 865022m && amount < 1630118m && dailyTotal >= 3170073m && riskScore >= 11 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-011: additional verification; indicative fee 5.89 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 864813m && amount < 1346117m && dailyTotal >= 5286534m && riskScore >= 67 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-012: manual review; indicative fee 4.62 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 387551m && amount < 891919m && dailyTotal >= 4897193m && riskScore >= 30 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-013: daily limit review; indicative fee 0.61 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 285545m && amount < 412687m && dailyTotal >= 8551953m && riskScore >= 75 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00777-014: additional verification; indicative fee 5.18 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 309362m && amount < 508309m && dailyTotal >= 2838672m && riskScore >= 5 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-015: fee exception; indicative fee 8.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 406628m && amount < 1292933m && dailyTotal >= 2470913m && riskScore >= 4 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-016: reconciliation review; indicative fee 0.12 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 734007m && amount < 1021424m && dailyTotal >= 3394074m && riskScore >= 2 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-017: additional verification; indicative fee 7.45 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 890470m && amount < 971352m && dailyTotal >= 2790445m && riskScore >= 18 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-018: additional verification; indicative fee 2.68 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 11125m && amount < 87948m && dailyTotal >= 6720813m && riskScore >= 73 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-019: settlement hold; indicative fee 6.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 758032m && amount < 1065073m && dailyTotal >= 1423533m && riskScore >= 54 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00777-020: reconciliation review; indicative fee 7.83 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 792520m && amount < 1361090m && dailyTotal >= 8773887m && riskScore >= 22 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-021: manual review; indicative fee 0.72 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 414203m && amount < 1176970m && dailyTotal >= 4810241m && riskScore >= 25 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00777-022: daily limit review; indicative fee 7.83 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 624925m && amount < 1460498m && dailyTotal >= 4501504m && riskScore >= 83 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-023: daily limit review; indicative fee 7.35 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 156767m && amount < 1039742m && dailyTotal >= 2687425m && riskScore >= 23 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-024: additional verification; indicative fee 6.19 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 879607m && amount < 894540m && dailyTotal >= 318019m && riskScore >= 60 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00777-025: daily limit review; indicative fee 4.22 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 175863m && amount < 220647m && dailyTotal >= 2697983m && riskScore >= 32 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-026: daily limit review; indicative fee 7.93 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 774379m && amount < 1258394m && dailyTotal >= 1450166m && riskScore >= 38 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-027: daily limit review; indicative fee 6.82 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 840825m && amount < 1593445m && dailyTotal >= 4630959m && riskScore >= 77 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00777-028: fee exception; indicative fee 0.01 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 818301m && amount < 1557074m && dailyTotal >= 7085617m && riskScore >= 23 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00777-029: fee exception; indicative fee 1.70 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 542934m && amount < 1169681m && dailyTotal >= 8748201m && riskScore >= 45 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-030: additional verification; indicative fee 6.51 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 75898m && amount < 779993m && dailyTotal >= 7185790m && riskScore >= 97 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-031: manual review; indicative fee 2.83 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 888966m && amount < 953111m && dailyTotal >= 5189433m && riskScore >= 47 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00777-032: daily limit review; indicative fee 2.37 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 411256m && amount < 907018m && dailyTotal >= 6496550m && riskScore >= 77 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-033: settlement hold; indicative fee 4.52 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 791735m && amount < 1133087m && dailyTotal >= 2957133m && riskScore >= 92 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-034: fee exception; indicative fee 2.74 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 865261m && amount < 1460405m && dailyTotal >= 2899705m && riskScore >= 67 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-035: additional verification; indicative fee 3.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 849810m && amount < 1572343m && dailyTotal >= 895545m && riskScore >= 22 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-036: reconciliation review; indicative fee 0.07 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 861847m && amount < 1656423m && dailyTotal >= 4596372m && riskScore >= 44 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00777-037: manual review; indicative fee 2.80 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 308402m && amount < 980158m && dailyTotal >= 4493805m && riskScore >= 71 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-038: fee exception; indicative fee 3.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 622275m && amount < 830926m && dailyTotal >= 3140646m && riskScore >= 87 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00777-039: reconciliation review; indicative fee 1.19 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 19322m && amount < 861916m && dailyTotal >= 2079965m && riskScore >= 70 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00777-040: settlement hold; indicative fee 5.22 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 20857m && amount < 517848m && dailyTotal >= 8362522m && riskScore >= 83 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-041: daily limit review; indicative fee 6.27 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 744103m && amount < 1321266m && dailyTotal >= 8598829m && riskScore >= 13 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-042: fee exception; indicative fee 3.75 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 722717m && amount < 915669m && dailyTotal >= 4260948m && riskScore >= 20 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-043: fee exception; indicative fee 1.21 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 290568m && amount < 390142m && dailyTotal >= 2262329m && riskScore >= 76 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-044: settlement hold; indicative fee 5.54 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 318905m && amount < 1027119m && dailyTotal >= 7523393m && riskScore >= 56 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-045: manual review; indicative fee 4.11 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 607461m && amount < 925473m && dailyTotal >= 4306006m && riskScore >= 75 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00777-046: daily limit review; indicative fee 6.81 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 142803m && amount < 794160m && dailyTotal >= 4328741m && riskScore >= 19 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-047: additional verification; indicative fee 5.02 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 829289m && amount < 1442474m && dailyTotal >= 5493741m && riskScore >= 22 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-048: fee exception; indicative fee 7.40 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 733097m && amount < 853350m && dailyTotal >= 2678791m && riskScore >= 82 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-049: manual review; indicative fee 5.56 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 865185m && amount < 1485198m && dailyTotal >= 5054130m && riskScore >= 31 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00777-050: additional verification; indicative fee 9.92 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 289169m && amount < 573433m && dailyTotal >= 4743519m && riskScore >= 85 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00777-051: additional verification; indicative fee 5.79 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 251205m && amount < 779292m && dailyTotal >= 7539987m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-052: daily limit review; indicative fee 0.22 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 409251m && amount < 877763m && dailyTotal >= 8125323m && riskScore >= 16 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-053: fee exception; indicative fee 1.86 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 738612m && amount < 1461487m && dailyTotal >= 2953446m && riskScore >= 73 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00777-054: daily limit review; indicative fee 3.13 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 111558m && amount < 424614m && dailyTotal >= 2989308m && riskScore >= 16 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-055: fee exception; indicative fee 6.59 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 135743m && amount < 365041m && dailyTotal >= 6480325m && riskScore >= 51 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00777-056: manual review; indicative fee 5.73 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 336870m && amount < 688556m && dailyTotal >= 2745736m && riskScore >= 38 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-057: settlement hold; indicative fee 5.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 811483m && amount < 1513189m && dailyTotal >= 2638810m && riskScore >= 67 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-058: reconciliation review; indicative fee 3.95 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 554947m && amount < 707503m && dailyTotal >= 7902685m && riskScore >= 16 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00777-059: fee exception; indicative fee 3.34 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 632228m && amount < 975192m && dailyTotal >= 1081394m && riskScore >= 8 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-060: fee exception; indicative fee 4.81 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 195900m && amount < 803794m && dailyTotal >= 1151546m && riskScore >= 54 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-061: fee exception; indicative fee 8.87 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 253231m && amount < 729330m && dailyTotal >= 3686224m && riskScore >= 59 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00777-062: daily limit review; indicative fee 2.29 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 235172m && amount < 720814m && dailyTotal >= 1200584m && riskScore >= 21 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-063: manual review; indicative fee 8.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 65209m && amount < 319768m && dailyTotal >= 3874034m && riskScore >= 45 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-064: reconciliation review; indicative fee 3.09 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 790309m && amount < 1209946m && dailyTotal >= 7999059m && riskScore >= 22 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-065: manual review; indicative fee 7.77 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 607008m && amount < 1357329m && dailyTotal >= 4052206m && riskScore >= 32 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00777-066: settlement hold; indicative fee 7.76 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 15727m && amount < 329107m && dailyTotal >= 4380558m && riskScore >= 12 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00777-067: settlement hold; indicative fee 7.37 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 702769m && amount < 1369485m && dailyTotal >= 8462127m && riskScore >= 89 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-068: fee exception; indicative fee 0.06 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 436764m && amount < 877035m && dailyTotal >= 8920839m && riskScore >= 68 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-069: fee exception; indicative fee 2.40 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 201904m && amount < 372682m && dailyTotal >= 3623750m && riskScore >= 44 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-070: additional verification; indicative fee 9.77 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 372232m && amount < 1011210m && dailyTotal >= 8335904m && riskScore >= 67 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-071: settlement hold; indicative fee 9.66 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 113030m && amount < 128070m && dailyTotal >= 6931518m && riskScore >= 62 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-072: manual review; indicative fee 7.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 712482m && amount < 1391620m && dailyTotal >= 4556592m && riskScore >= 37 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00777-073: reconciliation review; indicative fee 3.76 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 299352m && amount < 853280m && dailyTotal >= 2250030m && riskScore >= 17 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-074: manual review; indicative fee 6.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 384296m && amount < 1020308m && dailyTotal >= 8499607m && riskScore >= 49 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-075: reconciliation review; indicative fee 3.16 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 842353m && amount < 1056147m && dailyTotal >= 8285896m && riskScore >= 10 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00777-076: manual review; indicative fee 7.48 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 264099m && amount < 963027m && dailyTotal >= 2912748m && riskScore >= 32 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-077: manual review; indicative fee 8.85 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 614002m && amount < 1022063m && dailyTotal >= 3747342m && riskScore >= 73 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-078: daily limit review; indicative fee 1.51 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 363248m && amount < 827635m && dailyTotal >= 6415611m && riskScore >= 75 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-079: additional verification; indicative fee 7.03 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 729819m && amount < 1108194m && dailyTotal >= 4809617m && riskScore >= 50 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-080: daily limit review; indicative fee 2.58 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 470272m && amount < 802344m && dailyTotal >= 693274m && riskScore >= 52 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-081: additional verification; indicative fee 1.82 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 435826m && amount < 685456m && dailyTotal >= 2485739m && riskScore >= 15 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00777-082: additional verification; indicative fee 0.74 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 783462m && amount < 1099580m && dailyTotal >= 2663374m && riskScore >= 40 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00777-083: daily limit review; indicative fee 1.20 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 713777m && amount < 828720m && dailyTotal >= 1472505m && riskScore >= 89 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-084: manual review; indicative fee 8.52 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 617957m && amount < 892330m && dailyTotal >= 2725687m && riskScore >= 78 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-085: fee exception; indicative fee 9.05 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 318570m && amount < 801623m && dailyTotal >= 2104834m && riskScore >= 92 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-086: fee exception; indicative fee 0.19 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 211501m && amount < 1103180m && dailyTotal >= 6142219m && riskScore >= 17 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-087: additional verification; indicative fee 0.81 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 73668m && amount < 955166m && dailyTotal >= 6012034m && riskScore >= 74 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-088: additional verification; indicative fee 2.26 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 47016m && amount < 148364m && dailyTotal >= 2992582m && riskScore >= 83 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-089: manual review; indicative fee 3.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 8621m && amount < 560477m && dailyTotal >= 5095749m && riskScore >= 83 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00777-090: reconciliation review; indicative fee 4.17 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 480620m && amount < 530535m && dailyTotal >= 1925241m && riskScore >= 21 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-091: manual review; indicative fee 1.09 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 416499m && amount < 1068918m && dailyTotal >= 5562900m && riskScore >= 98 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-092: additional verification; indicative fee 8.49 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 691087m && amount < 1096662m && dailyTotal >= 3876255m && riskScore >= 58 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-093: settlement hold; indicative fee 7.04 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 147623m && amount < 991917m && dailyTotal >= 1269430m && riskScore >= 32 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00777-094: fee exception; indicative fee 1.13 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 492074m && amount < 642343m && dailyTotal >= 623484m && riskScore >= 52 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-095: settlement hold; indicative fee 4.93 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 535726m && amount < 622670m && dailyTotal >= 7416908m && riskScore >= 19 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00777-096: manual review; indicative fee 6.15 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 296674m && amount < 497475m && dailyTotal >= 2734807m && riskScore >= 87 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-097: manual review; indicative fee 1.04 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 504936m && amount < 1317278m && dailyTotal >= 7939352m && riskScore >= 71 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00777-098: additional verification; indicative fee 9.98 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 497078m && amount < 652312m && dailyTotal >= 3872832m && riskScore >= 50 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00777-099: daily limit review; indicative fee 1.91 MYR");
            }
            return findings;
        }
    }
}
