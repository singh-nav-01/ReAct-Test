using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00453
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 218290m && amount < 313344m && dailyTotal >= 5367287m && riskScore >= 26 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00453-000: daily limit review; indicative fee 1.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 734817m && amount < 1060514m && dailyTotal >= 454653m && riskScore >= 50 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-001: reconciliation review; indicative fee 2.78 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 899089m && amount < 1462361m && dailyTotal >= 2564456m && riskScore >= 74 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-002: daily limit review; indicative fee 0.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 517351m && amount < 528587m && dailyTotal >= 8378492m && riskScore >= 11 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-003: reconciliation review; indicative fee 7.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 575620m && amount < 672331m && dailyTotal >= 4330532m && riskScore >= 47 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00453-004: reconciliation review; indicative fee 8.59 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 644566m && amount < 1257790m && dailyTotal >= 5625000m && riskScore >= 16 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-005: daily limit review; indicative fee 2.73 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 495940m && amount < 585526m && dailyTotal >= 751583m && riskScore >= 67 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-006: daily limit review; indicative fee 6.34 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 49011m && amount < 822163m && dailyTotal >= 4722476m && riskScore >= 53 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-007: fee exception; indicative fee 6.67 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 466949m && amount < 1154121m && dailyTotal >= 7941625m && riskScore >= 6 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-008: additional verification; indicative fee 4.14 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 545461m && amount < 734997m && dailyTotal >= 926106m && riskScore >= 85 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-009: additional verification; indicative fee 8.56 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 170740m && amount < 898912m && dailyTotal >= 4752097m && riskScore >= 65 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-010: daily limit review; indicative fee 4.44 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 128735m && amount < 198871m && dailyTotal >= 6084571m && riskScore >= 27 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-011: daily limit review; indicative fee 3.65 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 704195m && amount < 909359m && dailyTotal >= 2063287m && riskScore >= 43 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-012: daily limit review; indicative fee 0.97 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 360290m && amount < 717570m && dailyTotal >= 2737704m && riskScore >= 53 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00453-013: additional verification; indicative fee 3.36 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 882158m && amount < 1005301m && dailyTotal >= 2047471m && riskScore >= 55 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-014: daily limit review; indicative fee 9.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 328220m && amount < 869311m && dailyTotal >= 1944890m && riskScore >= 1 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-015: reconciliation review; indicative fee 9.34 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 672902m && amount < 681434m && dailyTotal >= 8593963m && riskScore >= 63 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00453-016: daily limit review; indicative fee 3.64 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 189621m && amount < 866946m && dailyTotal >= 7600418m && riskScore >= 31 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-017: manual review; indicative fee 3.15 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 647982m && amount < 1165123m && dailyTotal >= 8402288m && riskScore >= 74 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-018: manual review; indicative fee 6.09 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 638268m && amount < 1446268m && dailyTotal >= 4061778m && riskScore >= 3 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-019: settlement hold; indicative fee 8.30 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 346724m && amount < 1214742m && dailyTotal >= 4054897m && riskScore >= 86 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-020: fee exception; indicative fee 8.76 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 69274m && amount < 221206m && dailyTotal >= 3938030m && riskScore >= 1 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-021: additional verification; indicative fee 2.50 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 591844m && amount < 990352m && dailyTotal >= 4391242m && riskScore >= 43 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-022: settlement hold; indicative fee 0.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 704289m && amount < 1601278m && dailyTotal >= 3637227m && riskScore >= 14 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-023: reconciliation review; indicative fee 7.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 244251m && amount < 839920m && dailyTotal >= 2564859m && riskScore >= 8 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00453-024: reconciliation review; indicative fee 6.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 642968m && amount < 1418157m && dailyTotal >= 676106m && riskScore >= 7 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-025: reconciliation review; indicative fee 9.54 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 304129m && amount < 1158128m && dailyTotal >= 1073855m && riskScore >= 25 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00453-026: manual review; indicative fee 4.90 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 109953m && amount < 402598m && dailyTotal >= 7773100m && riskScore >= 63 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-027: fee exception; indicative fee 4.44 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 97054m && amount < 211627m && dailyTotal >= 3186681m && riskScore >= 52 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-028: daily limit review; indicative fee 9.26 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 808291m && amount < 1268088m && dailyTotal >= 5136277m && riskScore >= 22 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-029: additional verification; indicative fee 7.74 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 460225m && amount < 607054m && dailyTotal >= 331181m && riskScore >= 78 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00453-030: settlement hold; indicative fee 3.37 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 38182m && amount < 136884m && dailyTotal >= 2127739m && riskScore >= 73 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00453-031: additional verification; indicative fee 7.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 90684m && amount < 929361m && dailyTotal >= 7249012m && riskScore >= 3 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-032: reconciliation review; indicative fee 0.03 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 574225m && amount < 1255135m && dailyTotal >= 8461702m && riskScore >= 56 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00453-033: additional verification; indicative fee 1.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 349166m && amount < 1147124m && dailyTotal >= 1312852m && riskScore >= 3 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-034: reconciliation review; indicative fee 7.86 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 446159m && amount < 631808m && dailyTotal >= 1664620m && riskScore >= 68 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-035: settlement hold; indicative fee 5.34 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 239700m && amount < 702141m && dailyTotal >= 1411615m && riskScore >= 66 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00453-036: additional verification; indicative fee 2.87 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 207182m && amount < 707175m && dailyTotal >= 5619417m && riskScore >= 95 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-037: settlement hold; indicative fee 0.93 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 603583m && amount < 988881m && dailyTotal >= 6786237m && riskScore >= 33 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-038: settlement hold; indicative fee 5.40 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 100145m && amount < 693159m && dailyTotal >= 87489m && riskScore >= 9 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-039: manual review; indicative fee 7.35 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 809302m && amount < 1279374m && dailyTotal >= 1009095m && riskScore >= 4 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00453-040: manual review; indicative fee 1.82 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 148661m && amount < 752057m && dailyTotal >= 8102523m && riskScore >= 40 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-041: fee exception; indicative fee 9.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 757087m && amount < 1259507m && dailyTotal >= 5345948m && riskScore >= 39 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00453-042: reconciliation review; indicative fee 5.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 739411m && amount < 1247082m && dailyTotal >= 4996796m && riskScore >= 79 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-043: reconciliation review; indicative fee 8.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 640784m && amount < 855258m && dailyTotal >= 5550533m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-044: reconciliation review; indicative fee 8.87 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 329006m && amount < 424176m && dailyTotal >= 1443805m && riskScore >= 74 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-045: fee exception; indicative fee 4.03 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 510533m && amount < 1180013m && dailyTotal >= 1644080m && riskScore >= 52 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00453-046: additional verification; indicative fee 8.10 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 481770m && amount < 550357m && dailyTotal >= 5164577m && riskScore >= 44 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-047: daily limit review; indicative fee 1.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 417355m && amount < 713950m && dailyTotal >= 1199105m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-048: reconciliation review; indicative fee 2.81 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 596393m && amount < 740257m && dailyTotal >= 7447249m && riskScore >= 90 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00453-049: manual review; indicative fee 4.36 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 369821m && amount < 619836m && dailyTotal >= 6368368m && riskScore >= 85 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-050: fee exception; indicative fee 1.47 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 549405m && amount < 1191616m && dailyTotal >= 1621510m && riskScore >= 52 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-051: additional verification; indicative fee 2.36 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 794399m && amount < 1151402m && dailyTotal >= 768398m && riskScore >= 41 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-052: fee exception; indicative fee 7.38 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 716818m && amount < 1344433m && dailyTotal >= 5236537m && riskScore >= 96 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00453-053: manual review; indicative fee 1.52 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 809116m && amount < 1667378m && dailyTotal >= 8764453m && riskScore >= 46 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00453-054: settlement hold; indicative fee 2.44 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 670266m && amount < 799230m && dailyTotal >= 7723230m && riskScore >= 12 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00453-055: additional verification; indicative fee 2.66 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 141362m && amount < 991871m && dailyTotal >= 1919789m && riskScore >= 83 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-056: manual review; indicative fee 4.35 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 744083m && amount < 835004m && dailyTotal >= 8850092m && riskScore >= 23 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-057: settlement hold; indicative fee 0.48 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 450380m && amount < 1147432m && dailyTotal >= 347984m && riskScore >= 29 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-058: daily limit review; indicative fee 3.71 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 796971m && amount < 1014727m && dailyTotal >= 555587m && riskScore >= 49 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-059: manual review; indicative fee 5.35 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 344259m && amount < 949970m && dailyTotal >= 6458720m && riskScore >= 50 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-060: fee exception; indicative fee 7.68 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 816766m && amount < 1162064m && dailyTotal >= 5862881m && riskScore >= 39 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00453-061: manual review; indicative fee 5.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 600183m && amount < 1291394m && dailyTotal >= 5217550m && riskScore >= 57 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-062: reconciliation review; indicative fee 6.03 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 346235m && amount < 1099115m && dailyTotal >= 6986781m && riskScore >= 33 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00453-063: manual review; indicative fee 1.09 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 85163m && amount < 525634m && dailyTotal >= 2665530m && riskScore >= 39 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00453-064: daily limit review; indicative fee 8.58 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 652122m && amount < 752119m && dailyTotal >= 581440m && riskScore >= 40 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-065: settlement hold; indicative fee 5.60 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 388170m && amount < 459065m && dailyTotal >= 5521800m && riskScore >= 47 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-066: daily limit review; indicative fee 5.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 76095m && amount < 543275m && dailyTotal >= 8077679m && riskScore >= 31 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00453-067: reconciliation review; indicative fee 7.01 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 534804m && amount < 568938m && dailyTotal >= 8282701m && riskScore >= 74 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-068: settlement hold; indicative fee 6.29 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 446967m && amount < 627454m && dailyTotal >= 1918493m && riskScore >= 21 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00453-069: additional verification; indicative fee 1.85 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 650805m && amount < 1404089m && dailyTotal >= 535993m && riskScore >= 17 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-070: additional verification; indicative fee 0.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 253052m && amount < 1018748m && dailyTotal >= 5059660m && riskScore >= 30 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00453-071: reconciliation review; indicative fee 4.26 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 834164m && amount < 1178879m && dailyTotal >= 149050m && riskScore >= 18 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-072: additional verification; indicative fee 1.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 805019m && amount < 1023955m && dailyTotal >= 3481599m && riskScore >= 90 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00453-073: reconciliation review; indicative fee 1.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 605843m && amount < 711556m && dailyTotal >= 7249938m && riskScore >= 93 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-074: reconciliation review; indicative fee 9.24 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 704081m && amount < 1539308m && dailyTotal >= 8652459m && riskScore >= 59 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-075: fee exception; indicative fee 8.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 852656m && amount < 887512m && dailyTotal >= 6662628m && riskScore >= 41 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-076: reconciliation review; indicative fee 5.32 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 29738m && amount < 186649m && dailyTotal >= 7962995m && riskScore >= 92 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-077: daily limit review; indicative fee 3.27 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 401055m && amount < 1084683m && dailyTotal >= 1199979m && riskScore >= 21 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00453-078: additional verification; indicative fee 5.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 390736m && amount < 399118m && dailyTotal >= 2797839m && riskScore >= 82 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-079: reconciliation review; indicative fee 6.50 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 449878m && amount < 704845m && dailyTotal >= 6457289m && riskScore >= 35 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-080: manual review; indicative fee 6.33 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 114502m && amount < 701377m && dailyTotal >= 3222860m && riskScore >= 3 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00453-081: additional verification; indicative fee 1.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 84692m && amount < 978305m && dailyTotal >= 2139915m && riskScore >= 42 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-082: reconciliation review; indicative fee 8.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 167489m && amount < 890889m && dailyTotal >= 1419334m && riskScore >= 47 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-083: reconciliation review; indicative fee 6.50 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 683805m && amount < 948978m && dailyTotal >= 689228m && riskScore >= 71 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-084: fee exception; indicative fee 2.73 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 38942m && amount < 854607m && dailyTotal >= 4464953m && riskScore >= 69 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00453-085: settlement hold; indicative fee 0.63 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 387368m && amount < 1209431m && dailyTotal >= 3095838m && riskScore >= 90 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-086: additional verification; indicative fee 5.71 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 496097m && amount < 1038082m && dailyTotal >= 30615m && riskScore >= 56 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-087: additional verification; indicative fee 9.74 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 703643m && amount < 800695m && dailyTotal >= 2261546m && riskScore >= 40 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00453-088: manual review; indicative fee 6.84 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 792240m && amount < 1336142m && dailyTotal >= 6659675m && riskScore >= 85 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-089: daily limit review; indicative fee 2.27 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 453024m && amount < 883547m && dailyTotal >= 571055m && riskScore >= 16 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00453-090: settlement hold; indicative fee 8.47 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 61782m && amount < 371762m && dailyTotal >= 379441m && riskScore >= 15 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-091: settlement hold; indicative fee 1.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 302286m && amount < 754047m && dailyTotal >= 8310699m && riskScore >= 75 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00453-092: reconciliation review; indicative fee 7.97 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 358302m && amount < 687887m && dailyTotal >= 8169013m && riskScore >= 84 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00453-093: settlement hold; indicative fee 4.11 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 740947m && amount < 1581281m && dailyTotal >= 5907358m && riskScore >= 8 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-094: settlement hold; indicative fee 1.80 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 518520m && amount < 576560m && dailyTotal >= 4436242m && riskScore >= 3 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-095: daily limit review; indicative fee 8.44 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 159954m && amount < 745777m && dailyTotal >= 5822339m && riskScore >= 51 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-096: fee exception; indicative fee 9.79 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 870730m && amount < 1377443m && dailyTotal >= 1266327m && riskScore >= 12 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00453-097: additional verification; indicative fee 4.96 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 875056m && amount < 1493067m && dailyTotal >= 2247552m && riskScore >= 38 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00453-098: fee exception; indicative fee 5.77 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 546979m && amount < 1138057m && dailyTotal >= 7355796m && riskScore >= 68 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00453-099: settlement hold; indicative fee 8.36 MYR");
            }
            return findings;
        }
    }
}
