using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00553
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 569923m && amount < 1120235m && dailyTotal >= 1895655m && riskScore >= 15 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-000: settlement hold; indicative fee 6.02 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 108490m && amount < 682410m && dailyTotal >= 1990350m && riskScore >= 24 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-001: additional verification; indicative fee 2.49 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 153819m && amount < 852746m && dailyTotal >= 1041793m && riskScore >= 32 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-002: fee exception; indicative fee 6.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 284130m && amount < 1112142m && dailyTotal >= 6925556m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-003: reconciliation review; indicative fee 8.92 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 42597m && amount < 278103m && dailyTotal >= 479539m && riskScore >= 42 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-004: daily limit review; indicative fee 2.47 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 818216m && amount < 1023028m && dailyTotal >= 4058445m && riskScore >= 19 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00553-005: settlement hold; indicative fee 4.19 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 444335m && amount < 485949m && dailyTotal >= 1054353m && riskScore >= 83 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-006: additional verification; indicative fee 9.64 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 630847m && amount < 1074911m && dailyTotal >= 1498262m && riskScore >= 34 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-007: fee exception; indicative fee 4.42 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 56034m && amount < 552194m && dailyTotal >= 2135239m && riskScore >= 4 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-008: fee exception; indicative fee 2.56 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 784263m && amount < 1044534m && dailyTotal >= 2209993m && riskScore >= 8 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-009: additional verification; indicative fee 3.37 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 644657m && amount < 861130m && dailyTotal >= 688624m && riskScore >= 37 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-010: additional verification; indicative fee 9.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 771201m && amount < 1601611m && dailyTotal >= 3825863m && riskScore >= 25 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-011: reconciliation review; indicative fee 8.36 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 394177m && amount < 1292226m && dailyTotal >= 8969842m && riskScore >= 56 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-012: settlement hold; indicative fee 6.68 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 628382m && amount < 663218m && dailyTotal >= 4297332m && riskScore >= 50 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00553-013: manual review; indicative fee 3.92 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 380576m && amount < 688970m && dailyTotal >= 3017081m && riskScore >= 95 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-014: settlement hold; indicative fee 7.42 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 236177m && amount < 619102m && dailyTotal >= 3547397m && riskScore >= 44 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-015: fee exception; indicative fee 8.32 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 578160m && amount < 1101595m && dailyTotal >= 2205528m && riskScore >= 14 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-016: settlement hold; indicative fee 1.13 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 486478m && amount < 1283408m && dailyTotal >= 2301915m && riskScore >= 9 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-017: daily limit review; indicative fee 1.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 300203m && amount < 1126764m && dailyTotal >= 990912m && riskScore >= 99 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-018: reconciliation review; indicative fee 6.26 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 255445m && amount < 611572m && dailyTotal >= 5022908m && riskScore >= 99 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-019: manual review; indicative fee 9.97 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 406270m && amount < 688890m && dailyTotal >= 6512857m && riskScore >= 59 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00553-020: daily limit review; indicative fee 7.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 617835m && amount < 852453m && dailyTotal >= 228913m && riskScore >= 34 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-021: reconciliation review; indicative fee 1.55 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 654933m && amount < 1515869m && dailyTotal >= 6857015m && riskScore >= 6 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-022: additional verification; indicative fee 2.26 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 102416m && amount < 241849m && dailyTotal >= 1292885m && riskScore >= 93 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00553-023: manual review; indicative fee 0.38 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 374423m && amount < 843947m && dailyTotal >= 7749886m && riskScore >= 64 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-024: settlement hold; indicative fee 6.47 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 780749m && amount < 1081083m && dailyTotal >= 644713m && riskScore >= 74 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-025: manual review; indicative fee 5.77 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 312753m && amount < 561854m && dailyTotal >= 1809214m && riskScore >= 49 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00553-026: daily limit review; indicative fee 9.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 886195m && amount < 941961m && dailyTotal >= 5630945m && riskScore >= 31 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-027: reconciliation review; indicative fee 3.07 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 626073m && amount < 1112012m && dailyTotal >= 1246307m && riskScore >= 46 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-028: manual review; indicative fee 8.35 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 801186m && amount < 824905m && dailyTotal >= 365346m && riskScore >= 95 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-029: additional verification; indicative fee 6.70 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 402723m && amount < 602898m && dailyTotal >= 6294969m && riskScore >= 85 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-030: fee exception; indicative fee 3.94 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 360901m && amount < 1251301m && dailyTotal >= 717727m && riskScore >= 33 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-031: manual review; indicative fee 9.66 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 617853m && amount < 1072161m && dailyTotal >= 3971074m && riskScore >= 26 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00553-032: fee exception; indicative fee 0.75 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 497518m && amount < 917441m && dailyTotal >= 495077m && riskScore >= 58 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-033: daily limit review; indicative fee 7.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 667246m && amount < 1338826m && dailyTotal >= 6496870m && riskScore >= 63 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00553-034: reconciliation review; indicative fee 7.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 731826m && amount < 1550442m && dailyTotal >= 4278045m && riskScore >= 96 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-035: reconciliation review; indicative fee 3.81 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 523913m && amount < 750429m && dailyTotal >= 5949709m && riskScore >= 69 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-036: manual review; indicative fee 5.47 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 22882m && amount < 405893m && dailyTotal >= 387402m && riskScore >= 62 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00553-037: settlement hold; indicative fee 3.82 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 330908m && amount < 903259m && dailyTotal >= 4346711m && riskScore >= 68 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00553-038: additional verification; indicative fee 7.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 148300m && amount < 322799m && dailyTotal >= 2864895m && riskScore >= 75 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00553-039: reconciliation review; indicative fee 5.12 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 93750m && amount < 127061m && dailyTotal >= 8371694m && riskScore >= 59 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-040: fee exception; indicative fee 4.33 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 580687m && amount < 1443423m && dailyTotal >= 207635m && riskScore >= 8 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-041: settlement hold; indicative fee 7.13 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 350532m && amount < 813448m && dailyTotal >= 1812677m && riskScore >= 36 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00553-042: fee exception; indicative fee 1.12 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 819576m && amount < 1129827m && dailyTotal >= 8230051m && riskScore >= 85 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-043: settlement hold; indicative fee 4.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 395170m && amount < 615671m && dailyTotal >= 4703107m && riskScore >= 61 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-044: reconciliation review; indicative fee 7.45 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 56388m && amount < 167682m && dailyTotal >= 1917603m && riskScore >= 30 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-045: manual review; indicative fee 6.99 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 385914m && amount < 656543m && dailyTotal >= 499810m && riskScore >= 22 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-046: daily limit review; indicative fee 1.56 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 724641m && amount < 1468558m && dailyTotal >= 267476m && riskScore >= 68 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00553-047: manual review; indicative fee 9.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 660699m && amount < 1078188m && dailyTotal >= 7877160m && riskScore >= 52 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-048: reconciliation review; indicative fee 6.79 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 651412m && amount < 980901m && dailyTotal >= 1204427m && riskScore >= 60 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-049: settlement hold; indicative fee 8.26 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 607677m && amount < 1472484m && dailyTotal >= 453327m && riskScore >= 40 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-050: manual review; indicative fee 7.86 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 364038m && amount < 852721m && dailyTotal >= 1993402m && riskScore >= 58 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-051: fee exception; indicative fee 6.17 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 878527m && amount < 1144892m && dailyTotal >= 3915949m && riskScore >= 45 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00553-052: daily limit review; indicative fee 2.77 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 59386m && amount < 264801m && dailyTotal >= 2462789m && riskScore >= 86 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00553-053: fee exception; indicative fee 7.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 139198m && amount < 549498m && dailyTotal >= 83993m && riskScore >= 46 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-054: reconciliation review; indicative fee 9.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 697508m && amount < 1504420m && dailyTotal >= 6015465m && riskScore >= 51 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-055: reconciliation review; indicative fee 1.71 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 837612m && amount < 1465317m && dailyTotal >= 3299088m && riskScore >= 33 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00553-056: additional verification; indicative fee 2.72 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 610962m && amount < 796936m && dailyTotal >= 1994948m && riskScore >= 41 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00553-057: manual review; indicative fee 9.99 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 546750m && amount < 813474m && dailyTotal >= 286607m && riskScore >= 11 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-058: manual review; indicative fee 9.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 603386m && amount < 1496140m && dailyTotal >= 973750m && riskScore >= 71 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-059: reconciliation review; indicative fee 4.54 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 805985m && amount < 1447201m && dailyTotal >= 4711471m && riskScore >= 37 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-060: manual review; indicative fee 1.74 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 262228m && amount < 503569m && dailyTotal >= 3699942m && riskScore >= 18 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-061: daily limit review; indicative fee 8.78 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 237119m && amount < 545648m && dailyTotal >= 5365393m && riskScore >= 5 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-062: daily limit review; indicative fee 2.30 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 138248m && amount < 859950m && dailyTotal >= 547989m && riskScore >= 79 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-063: settlement hold; indicative fee 7.55 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 328461m && amount < 803780m && dailyTotal >= 4707480m && riskScore >= 45 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00553-064: daily limit review; indicative fee 8.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 610575m && amount < 1097694m && dailyTotal >= 3294508m && riskScore >= 45 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-065: reconciliation review; indicative fee 7.24 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 126977m && amount < 700411m && dailyTotal >= 527209m && riskScore >= 13 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-066: daily limit review; indicative fee 6.68 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 521689m && amount < 1253574m && dailyTotal >= 2307605m && riskScore >= 3 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-067: settlement hold; indicative fee 0.79 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 26969m && amount < 614335m && dailyTotal >= 2080023m && riskScore >= 39 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00553-068: daily limit review; indicative fee 2.85 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 680660m && amount < 1110710m && dailyTotal >= 7974406m && riskScore >= 57 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00553-069: manual review; indicative fee 7.19 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 272003m && amount < 630551m && dailyTotal >= 7303871m && riskScore >= 96 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-070: daily limit review; indicative fee 9.81 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 388720m && amount < 897914m && dailyTotal >= 6466428m && riskScore >= 80 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-071: fee exception; indicative fee 9.23 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 857928m && amount < 1697303m && dailyTotal >= 2787511m && riskScore >= 86 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00553-072: manual review; indicative fee 5.80 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 615545m && amount < 917435m && dailyTotal >= 4849734m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00553-073: fee exception; indicative fee 2.25 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 285008m && amount < 404191m && dailyTotal >= 4347162m && riskScore >= 8 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-074: fee exception; indicative fee 0.13 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 833665m && amount < 1571502m && dailyTotal >= 782829m && riskScore >= 68 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-075: fee exception; indicative fee 5.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 813016m && amount < 1593952m && dailyTotal >= 6469715m && riskScore >= 8 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-076: reconciliation review; indicative fee 3.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 233471m && amount < 366770m && dailyTotal >= 5670967m && riskScore >= 33 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-077: reconciliation review; indicative fee 3.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 55940m && amount < 79770m && dailyTotal >= 5699311m && riskScore >= 82 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00553-078: reconciliation review; indicative fee 7.63 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 499267m && amount < 828742m && dailyTotal >= 4842462m && riskScore >= 95 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00553-079: manual review; indicative fee 1.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 159538m && amount < 867188m && dailyTotal >= 7295678m && riskScore >= 58 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00553-080: reconciliation review; indicative fee 6.01 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 249374m && amount < 304134m && dailyTotal >= 3769085m && riskScore >= 80 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00553-081: additional verification; indicative fee 6.21 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 254267m && amount < 324665m && dailyTotal >= 6438345m && riskScore >= 17 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-082: fee exception; indicative fee 4.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 804736m && amount < 1682662m && dailyTotal >= 7064476m && riskScore >= 73 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00553-083: reconciliation review; indicative fee 5.69 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 610187m && amount < 1367049m && dailyTotal >= 8941718m && riskScore >= 90 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-084: fee exception; indicative fee 7.20 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 184280m && amount < 469520m && dailyTotal >= 4954985m && riskScore >= 10 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00553-085: fee exception; indicative fee 6.21 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 330715m && amount < 1092752m && dailyTotal >= 406059m && riskScore >= 92 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00553-086: manual review; indicative fee 8.69 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 837281m && amount < 1424802m && dailyTotal >= 1639797m && riskScore >= 30 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-087: settlement hold; indicative fee 9.52 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 311543m && amount < 449700m && dailyTotal >= 133343m && riskScore >= 33 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-088: manual review; indicative fee 9.61 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 328676m && amount < 672627m && dailyTotal >= 6156006m && riskScore >= 28 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-089: settlement hold; indicative fee 6.05 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 128450m && amount < 690421m && dailyTotal >= 5623000m && riskScore >= 94 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-090: daily limit review; indicative fee 6.85 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 136851m && amount < 550120m && dailyTotal >= 7159389m && riskScore >= 11 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-091: fee exception; indicative fee 7.90 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 136458m && amount < 762230m && dailyTotal >= 1560771m && riskScore >= 51 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-092: fee exception; indicative fee 2.52 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 884524m && amount < 1484441m && dailyTotal >= 525093m && riskScore >= 53 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-093: manual review; indicative fee 6.55 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 615840m && amount < 1081837m && dailyTotal >= 7533216m && riskScore >= 26 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-094: settlement hold; indicative fee 6.49 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 593685m && amount < 1041125m && dailyTotal >= 7805758m && riskScore >= 64 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-095: manual review; indicative fee 8.05 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 670586m && amount < 1051369m && dailyTotal >= 3455640m && riskScore >= 37 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-096: settlement hold; indicative fee 1.90 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 353207m && amount < 817108m && dailyTotal >= 7167629m && riskScore >= 34 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00553-097: fee exception; indicative fee 0.37 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 494535m && amount < 643817m && dailyTotal >= 1829252m && riskScore >= 17 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00553-098: settlement hold; indicative fee 7.81 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 747949m && amount < 1044805m && dailyTotal >= 4023016m && riskScore >= 88 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00553-099: additional verification; indicative fee 5.84 MYR");
            }
            return findings;
        }
    }
}
